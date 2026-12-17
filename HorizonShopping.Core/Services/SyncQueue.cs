
using HorizonShopping.Core.Models;
using System.Text.Json;

namespace HorizonShopping.Core.Services
{
    public sealed class SyncChange
    {
        public Guid ChangeId { get; set; }
        public string EntityType { get; set; } = string.Empty;
        public Guid EntityId { get; set; }
        public string Operation { get; set; } = string.Empty;
        public string PayloadJson { get; set; } = string.Empty;
        public DateTime CreatedAtUtc { get; set; }
    }

    public sealed class SyncQueue
    {
        private readonly string _rutaArchivo;
        private readonly object _lock = new();

        // Opciones para guardar y cargar el archivo de la cola.
        // Conservamos los nombres originales de sus propiedades.
        private readonly JsonSerializerOptions _queueJsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        // Opciones para serializar los modelos que enviaremos a Supabase.
        // Ejemplo: EsPredeterminada -> es_predeterminada.
        private readonly JsonSerializerOptions _payloadJsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        };

        private List<SyncChange> _pendientes = new();

        public SyncQueue(string rutaArchivo)
        {
            if (string.IsNullOrWhiteSpace(rutaArchivo))
                throw new ArgumentException("La ruta de la cola no es válida.",nameof(rutaArchivo));

            _rutaArchivo = rutaArchivo;

            Cargar();
        }

        public void RegistrarProducto(Producto producto)
        {
            if (producto is null)
                throw new ArgumentNullException(nameof(producto));

            Registrar(
                "producto",
                producto.Id,
                producto.DeletedAt.HasValue ? "delete" : "upsert",
                JsonSerializer.Serialize(producto,_payloadJsonOptions));
        }

        public void RegistrarSeccion(SeccionModel seccion)
        {
            if (seccion is null)
                throw new ArgumentNullException(nameof(seccion));

            Registrar(
                "seccion",
                seccion.Id,
                seccion.DeletedAt.HasValue ? "delete" : "upsert",
                JsonSerializer.Serialize(seccion,_payloadJsonOptions));
        }

        private void Registrar(
            string entityType,
            Guid entityId,
            string operation,
            string payloadJson)
        {
            lock (_lock)
            {
                _pendientes.RemoveAll(c =>
                    c.EntityType == entityType &&
                    c.EntityId == entityId);

                _pendientes.Add(new SyncChange
                {
                    ChangeId = Guid.NewGuid(),
                    EntityType = entityType,
                    EntityId = entityId,
                    Operation = operation,
                    PayloadJson = payloadJson,
                    CreatedAtUtc = DateTime.UtcNow
                });

                Guardar();
            }
        }

        public List<SyncChange> ObtenerPendientes()
        {
            lock (_lock)
            {
                return _pendientes
                    .OrderBy(c => c.CreatedAtUtc)
                    .ToList();
            }
        }

        public void Confirmar(IEnumerable<Guid> changeIds)
        {
            if (changeIds is null)
                throw new ArgumentNullException(nameof(changeIds));

            HashSet<Guid> confirmados = changeIds.ToHashSet();

            if (confirmados.Count == 0)
                return;

            lock (_lock)
            {
                _pendientes.RemoveAll(c =>
                    confirmados.Contains(c.ChangeId));

                Guardar();
            }
        }

        public void Vaciar()
        {
            lock (_lock)
            {
                _pendientes.Clear();
                Guardar();
            }
        }

        private void Cargar()
        {
            if (!File.Exists(_rutaArchivo))
                return;

            string json = File.ReadAllText(_rutaArchivo);

            if (string.IsNullOrWhiteSpace(json))
                return;

            _pendientes =
                JsonSerializer.Deserialize<List<SyncChange>>(
                    json,
                    _queueJsonOptions) ?? new List<SyncChange>();
        }

        private void Guardar()
        {
            string? directorio = Path.GetDirectoryName(_rutaArchivo);

            if (!string.IsNullOrWhiteSpace(directorio))
                Directory.CreateDirectory(directorio);

            string temporal = _rutaArchivo + ".tmp";

            string json = JsonSerializer.Serialize(
                _pendientes,
                _queueJsonOptions);

            File.WriteAllText(temporal,json);

            File.Move(temporal,_rutaArchivo,true);
        }
    }
}
