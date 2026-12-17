using HorizonShopping.Core.Models;
using HorizonShopping.Core.Repositories;
using HorizonShopping.Core.Services;

namespace HorizonShopping.Core.Controllers
{
    public class SeccionController
    {
        private readonly SeccionRepository _repo;
        private readonly SyncQueue? _syncQueue;

        public SeccionController(SeccionRepository repository, SyncQueue? syncQueue = null)
        {
            _repo = repository;
            _syncQueue = syncQueue;
        }

        public SeccionModel CrearSeccion(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre no puede estar vacío.");

            if (_repo.ExisteSeccion(nombre))
                throw new ArgumentException($"La sección {nombre} ya existe.");

            SeccionModel seccion = new SeccionModel(nombre.Trim());

            _repo.AnyadirSeccion(seccion);
            _syncQueue?.RegistrarSeccion(seccion);

            return seccion;
        }

        public void ImportarSeccion(SeccionModel seccion)
        {
            if (seccion is null)
                throw new ArgumentNullException(nameof(seccion));

            SeccionModel? existente = _repo.ObtenerTodasCompletas().FirstOrDefault(s => s.Id == seccion.Id);

            if (existente is null)
            {
                _repo.AnyadirSeccion(seccion);
                return;
            }

            existente.Nombre = seccion.Nombre;
            existente.EsPredeterminada = seccion.EsPredeterminada;
            existente.UpdatedAt = seccion.UpdatedAt;
            existente.DeletedAt = seccion.DeletedAt;
        }

        public void InicializarSeccionesPredeterminadas()
        {
            if (!_repo.ExisteSeccion("Supermercado"))
            {
                SeccionModel seccion = new SeccionModel("Supermercado",true);
                _repo.AnyadirSeccion(seccion);               
            }

            if (!_repo.ExisteSeccion("Mercado"))
            {
                SeccionModel seccion = new SeccionModel("Mercado",true);
                _repo.AnyadirSeccion(seccion);               
            }

            if (!_repo.ExisteSeccion("Farmacia"))
            {
                SeccionModel seccion = new SeccionModel("Farmacia",true);
                _repo.AnyadirSeccion(seccion);                
            }

            if (!_repo.ExisteSeccion("Droguería"))
            {
                SeccionModel seccion = new SeccionModel("Droguería",true);
                _repo.AnyadirSeccion(seccion);             
            }
        }

        public void EliminarSeccion(SeccionModel seccion)
        {
            if (seccion is null)
                throw new ArgumentNullException(nameof(seccion));

            _repo.EliminarSeccion(seccion);

            SeccionModel? actualizada = _repo.ObtenerTodasCompletas()
                .FirstOrDefault(s => s.Id == seccion.Id);

            if (actualizada is not null)
                _syncQueue?.RegistrarSeccion(actualizada);
        }

        public void BorrarTodas()
        {
            List<SeccionModel> secciones = _repo.ObtenerTodasCompletas()
                .Where(s => s.DeletedAt is null)
                .ToList();

            _repo.EliminarTodas();

            foreach (SeccionModel seccion in secciones)
            {
                _syncQueue?.RegistrarSeccion(seccion);
            }
        }
        public void ModificarSeccion(SeccionModel seccion, string nuevoNombre)
        {
            if (seccion is null)
                throw new ArgumentNullException(nameof(seccion));

            if (string.IsNullOrWhiteSpace(nuevoNombre))
                throw new ArgumentException("El nombre no puede estar vacío.");

            nuevoNombre = nuevoNombre.Trim();

            if (_repo.ExisteSeccion(nuevoNombre) && !seccion.Nombre.Equals(nuevoNombre, StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException($"La sección {nuevoNombre} ya existe.");
            }

            _repo.ModificarSeccion(seccion, nuevoNombre);
            _syncQueue?.RegistrarSeccion(seccion);
        }

        public List<SeccionModel> ObtenerTodas() => _repo.ObtenerTodas();

        public List<SeccionModel> ObtenerTodasCompletas() => _repo.ObtenerTodasCompletas();

        public SeccionModel? BuscarSeccion(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre no puede estar vacío.");

            return _repo.BuscarSeccion(nombre);
        }

        public void Guardar() => _repo.Guardar();

        public void Cargar() => _repo.Cargar();
    }
}