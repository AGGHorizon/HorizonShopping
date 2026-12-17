
using HorizonShopping.Core.Controllers;
using HorizonShopping.Core.Models;
using HorizonShopping.Core.Models.Supabase;
using HorizonShopping.Core.Repositories;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace HorizonShopping.Core.Services
{
    public class SincronizacionService
    {
        private readonly ShoppingController _controller;
        private readonly SeccionController _seccionController;
        private readonly SupabaseService _supabaseService;
        private readonly SyncQueue _syncQueue;

        private readonly SemaphoreSlim _bloqueoSincronizacion = new(1,1);

        private const int MaximoCambiosPorLote = 500;

        public SincronizacionService(
            ShoppingController controller,
            SeccionController seccionController,
            SupabaseService supabaseService,
            SeccionSupabaseRepository seccionRepository,
            ProductoSupabaseRepository productoRepository,
            SyncQueue syncQueue)
        {
            _controller = controller;
            _seccionController = seccionController;
            _supabaseService = supabaseService;
            _syncQueue = syncQueue;

            // Se mantienen las dependencias de los repositorios
            // Supabase para no alterar la configuración existente
            // de inyección de dependencias.
        }

        public async Task<bool> SincronizarAsync()
        {
            await _bloqueoSincronizacion.WaitAsync();

            try
            {
                return await SincronizarInternamenteAsync();
            }
            finally
            {
                _bloqueoSincronizacion.Release();
            }
        }

        private async Task<bool> SincronizarInternamenteAsync()
        {
            await _supabaseService.InicializarAsync();

            ListaSupabase? lista =
                await _supabaseService.ObtenerListaDispositivoAsync();

            if (lista is null)
                return false;

            // Capturamos una fotografía de la cola.
            // Los cambios nuevos que entren durante la sincronización
            // conservarán sus propios ChangeId.
            List<SyncChange> pendientes = _syncQueue
                .ObtenerPendientes()
                .Take(MaximoCambiosPorLote)
                .ToList();

            JsonElement cambiosJson = CrearCambiosJson(pendientes);

            string respuesta = await _supabaseService
                .SincronizarListaAsync(cambiosJson);

            using JsonDocument documento =
                JsonDocument.Parse(respuesta);

            JsonElement raiz = documento.RootElement;

            if (raiz.ValueKind != JsonValueKind.Object)
                throw new InvalidOperationException(
                    "Supabase devolvió una respuesta de sincronización no válida.");

            Guid listaRespuesta = ObtenerGuid(raiz,"lista_id");

            if (listaRespuesta != lista.Id)
                throw new InvalidOperationException(
                    "La lista del dispositivo ha cambiado durante la sincronización.");

            long desdeVersion = ObtenerLong(raiz,"desde_version");
            long versionActual = ObtenerLong(raiz,"version_actual");

            if (versionActual < desdeVersion)
                throw new InvalidOperationException(
                    "Supabase devolvió una versión de sincronización inferior al cursor.");

            JsonElement seccionesJson =
                ObtenerArray(raiz,"secciones");

            JsonElement productosJson =
                ObtenerArray(raiz,"productos");

            bool huboCambios =
                pendientes.Count > 0 ||
                seccionesJson.GetArrayLength() > 0 ||
                productosJson.GetArrayLength() > 0;

            // IMPORTAR PRIMERO LAS SECCIONES.
            // Los productos dependen de sus identificadores.
            foreach (JsonElement elemento in seccionesJson.EnumerateArray())
            {
                SeccionModel seccion = ConvertirSeccion(elemento);

                _seccionController.ImportarSeccion(seccion);
            }

            // IMPORTAR PRODUCTOS, INCLUIDOS LOS ELIMINADOS.
            foreach (JsonElement elemento in productosJson.EnumerateArray())
            {
                Producto producto = ConvertirProducto(elemento);

                _controller.ImportarProducto(producto);
            }

            // PERSISTIR AMBOS REPOSITORIOS ANTES DE CONFIRMAR
            // LA COLA O AVANZAR EL CURSOR REMOTO.
            _seccionController.Guardar();
            _controller.Guardar();


            // Confirmamos primero en Supabase que el dispositivo
            // ha recibido y guardado correctamente esta versión.
            string confirmacion = await _supabaseService
                .ConfirmarVersionSincronizacionAsync(
                    lista.Id,
                    versionActual);

            // Comprobamos que Supabase ha confirmado exactamente
            // la lista y la versión que acabamos de sincronizar.
            ValidarConfirmacionVersion(
                confirmacion,
                lista.Id,
                versionActual);

            // Solo después de confirmar la versión remota
            // eliminamos de la cola los cambios enviados.
            if (pendientes.Count > 0)
            {
                _syncQueue.Confirmar(
                    pendientes.Select(c => c.ChangeId));
            }


            // LIMPIEZA DE ELIMINACIONES CONFIRMADAS.
            // Es una operación secundaria: si falla,
            // no debe interrumpir la sincronización.

            try
            {
                string resultadoLimpieza = await _supabaseService
                    .LimpiarEliminacionesConfirmadasAsync(lista.Id);

                System.Diagnostics.Debug.WriteLine(
                    "LIMPIEZA SUPABASE: " + resultadoLimpieza);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "ERROR EN LIMPIEZA DE ELIMINACIONES: " + ex);
            }


            // Registrar el último acceso es una operación secundaria.
            // Si falla, no debe invalidar la sincronización completada.
            try
            {
                await _supabaseService.RegistrarUltimoAccesoAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "No se pudo actualizar el último acceso: " + ex);
            }


            return huboCambios;
        }

        private static void ValidarConfirmacionVersion(
    string respuesta,
    Guid listaEsperada,
    long versionEsperada)
        {
            using JsonDocument documento = JsonDocument.Parse(respuesta);

            JsonElement raiz = documento.RootElement;

            if (raiz.ValueKind != JsonValueKind.Object)
            {
                throw new InvalidOperationException(
                    "La confirmación de versión recibida de Supabase no es válida.");
            }

            if (!raiz.TryGetProperty("correcto",out JsonElement correcto) ||
                correcto.ValueKind != JsonValueKind.True)
            {
                throw new InvalidOperationException(
                    "Supabase no ha confirmado correctamente la sincronización.");
            }

            if (!raiz.TryGetProperty("lista_id",out JsonElement listaIdElemento) ||
                listaIdElemento.ValueKind != JsonValueKind.String ||
                !Guid.TryParse(listaIdElemento.GetString(),out Guid listaId))
            {
                throw new InvalidOperationException(
                    "Supabase ha devuelto un identificador de lista no válido.");
            }

            if (listaId != listaEsperada)
            {
                throw new InvalidOperationException(
                    "Supabase ha confirmado una lista diferente de la esperada.");
            }

            if (!raiz.TryGetProperty("version_confirmada",out JsonElement versionElemento) ||
                !versionElemento.TryGetInt64(out long versionConfirmada))
            {
                throw new InvalidOperationException(
                    "Supabase ha devuelto una versión confirmada no válida.");
            }

            if (versionConfirmada != versionEsperada)
            {
                throw new InvalidOperationException(
                    "La versión confirmada por Supabase no coincide con la versión sincronizada.");
            }
        }

        private static JsonElement CrearCambiosJson(
            List<SyncChange> cambios)
        {
            JsonArray operaciones = new();

            foreach (SyncChange cambio in cambios)
            {
                JsonNode? payload = JsonNode.Parse(cambio.PayloadJson);

                if (payload is not JsonObject)
                    throw new InvalidOperationException(
                        $"El contenido del cambio {cambio.ChangeId} no es un objeto JSON válido.");

                JsonObject operacion = new()
                {
                    ["change_id"] = cambio.ChangeId.ToString(),
                    ["entity_id"] = cambio.EntityId.ToString(),
                    ["entity_type"] = cambio.EntityType,
                    ["operation"] = cambio.Operation,
                    ["payload"] = payload
                };

                operaciones.Add(operacion);
            }

            using JsonDocument documento =
                JsonDocument.Parse(operaciones.ToJsonString());

            return documento.RootElement.Clone();
        }

        private static SeccionModel ConvertirSeccion(
            JsonElement elemento)
        {
            Guid id = ObtenerGuid(elemento,"id");

            string nombre = ObtenerString(elemento,"nombre");

            SeccionModel seccion = new(nombre)
            {
                Id = id,
                EsPredeterminada = ObtenerBoolean(
                    elemento,
                    "predeterminada"),
                UpdatedAt = ObtenerDateTime(
                    elemento,
                    "updated_at"),
                DeletedAt = ObtenerDateTimeNullable(
                    elemento,
                    "deleted_at")
            };

            return seccion;
        }

        private static Producto ConvertirProducto(
            JsonElement elemento)
        {
            Producto producto = new()
            {
                Id = ObtenerGuid(elemento,"id"),
                SeccionId = ObtenerGuid(elemento,"seccion_id"),
                Nombre = ObtenerString(elemento,"nombre"),
                Cantidad = ObtenerIntNullable(elemento,"cantidad"),
                UpdatedAt = ObtenerDateTime(
                    elemento,
                    "updated_at"),
                DeletedAt = ObtenerDateTimeNullable(
                    elemento,
                    "deleted_at")
            };

            return producto;
        }

        private static JsonElement ObtenerArray(
            JsonElement objeto,
            string propiedad)
        {
            if (!objeto.TryGetProperty(
                propiedad,
                out JsonElement elemento) ||
                elemento.ValueKind != JsonValueKind.Array)
            {
                throw new InvalidOperationException(
                    $"La respuesta de Supabase no contiene el array '{propiedad}'.");
            }

            return elemento;
        }

        private static Guid ObtenerGuid(
            JsonElement objeto,
            string propiedad)
        {
            if (!objeto.TryGetProperty(
                propiedad,
                out JsonElement elemento) ||
                elemento.ValueKind != JsonValueKind.String ||
                !Guid.TryParse(elemento.GetString(),out Guid resultado))
            {
                throw new InvalidOperationException(
                    $"El identificador '{propiedad}' recibido de Supabase no es válido.");
            }

            return resultado;
        }

        private static long ObtenerLong(
            JsonElement objeto,
            string propiedad)
        {
            if (!objeto.TryGetProperty(
                propiedad,
                out JsonElement elemento) ||
                !elemento.TryGetInt64(out long resultado))
            {
                throw new InvalidOperationException(
                    $"La versión '{propiedad}' recibida de Supabase no es válida.");
            }

            return resultado;
        }

        private static string ObtenerString(
            JsonElement objeto,
            string propiedad)
        {
            if (!objeto.TryGetProperty(
                propiedad,
                out JsonElement elemento) ||
                elemento.ValueKind != JsonValueKind.String)
            {
                throw new InvalidOperationException(
                    $"Falta el campo '{propiedad}' en la respuesta de Supabase.");
            }

            return elemento.GetString() ?? string.Empty;
        }

        private static bool ObtenerBoolean(
            JsonElement objeto,
            string propiedad)
        {
            if (!objeto.TryGetProperty(
                propiedad,
                out JsonElement elemento) ||
                (elemento.ValueKind != JsonValueKind.True &&
                 elemento.ValueKind != JsonValueKind.False))
            {
                throw new InvalidOperationException(
                    $"El campo '{propiedad}' recibido de Supabase no es válido.");
            }

            return elemento.GetBoolean();
        }

        private static int? ObtenerIntNullable(
            JsonElement objeto,
            string propiedad)
        {
            if (!objeto.TryGetProperty(
                propiedad,
                out JsonElement elemento))
            {
                throw new InvalidOperationException(
                    $"Falta el campo '{propiedad}' en la respuesta de Supabase.");
            }

            if (elemento.ValueKind == JsonValueKind.Null)
                return null;

            if (!elemento.TryGetInt32(out int resultado))
                throw new InvalidOperationException(
                    $"El campo '{propiedad}' recibido de Supabase no es válido.");

            return resultado;
        }

        private static DateTime ObtenerDateTime(
            JsonElement objeto,
            string propiedad)
        {
            DateTime? fecha = ObtenerDateTimeNullable(
                objeto,
                propiedad);

            if (!fecha.HasValue)
                throw new InvalidOperationException(
                    $"La fecha '{propiedad}' recibida de Supabase no es válida.");

            return fecha.Value;
        }

        private static DateTime? ObtenerDateTimeNullable(
            JsonElement objeto,
            string propiedad)
        {
            if (!objeto.TryGetProperty(
                propiedad,
                out JsonElement elemento))
            {
                throw new InvalidOperationException(
                    $"Falta el campo '{propiedad}' en la respuesta de Supabase.");
            }

            if (elemento.ValueKind == JsonValueKind.Null)
                return null;

            if (elemento.ValueKind != JsonValueKind.String)
                throw new InvalidOperationException(
                    $"La fecha '{propiedad}' recibida de Supabase no es válida.");

            string? texto = elemento.GetString();

            if (string.IsNullOrWhiteSpace(texto))
                return null;

            if (!DateTime.TryParse(
                texto,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal |
                DateTimeStyles.AdjustToUniversal,
                out DateTime fecha))
            {
                throw new InvalidOperationException(
                    $"No se pudo interpretar la fecha '{propiedad}' recibida de Supabase.");
            }

            return fecha;
        }
    }
}
