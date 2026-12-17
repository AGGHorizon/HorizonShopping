using HorizonShopping.Core.Models;
using HorizonShopping.Core.Repositories;
using HorizonShopping.Core.Services;

namespace HorizonShopping.Core.Controllers
{
    public class ShoppingController
    {
        private readonly ShoppingRepository _repo;
        private readonly SyncQueue? _syncQueue;

        public ShoppingController(ShoppingRepository repository, SyncQueue? syncQueue = null)
        {
            _repo = repository;
            _syncQueue = syncQueue;
        }

        public Producto CrearProducto(string nombre, int? cantidad, Guid seccionId)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("Este campo no puede estar vacío. Por favor introduzca el nombre del producto.");

            if (cantidad != null && cantidad <= 0)
                throw new ArgumentException("La cantidad debe ser mayor que 0.");

            Producto nuevoProducto = new Producto(nombre.Trim(), cantidad, seccionId);

            _repo.GuardarProducto(nuevoProducto);
            _syncQueue?.RegistrarProducto(nuevoProducto);

            return nuevoProducto;
        }

        public Producto? BuscarProducto(string nombreProducto)
        {
            if (string.IsNullOrWhiteSpace(nombreProducto))
                throw new ArgumentException("Este campo no puede estar vacío. Por favor introduzca el nombre del producto.");

            return _repo.BuscarProducto(nombreProducto);
        }

        public Producto? BuscarProducto(Guid id)
        {
            return _repo.BuscarProducto(id);
        }

        public void ImportarProducto(Producto producto)
        {
            if (producto is null)
                throw new ArgumentNullException(nameof(producto));

            _repo.ReemplazarProducto(
                producto);
        }

        public void BorrarProducto(Producto producto)
        {
            if (producto is null)
                throw new ArgumentNullException(nameof(producto));

            _repo.EliminarProducto(producto);

            Producto? actualizado = _repo.ObtenerTodosCompletos()
                .FirstOrDefault(p => p.Id == producto.Id);

            if (actualizado is not null)
                _syncQueue?.RegistrarProducto(actualizado);
        }

        public void BorrarTodo()
        {
            List<Producto> productos = _repo.ObtenerTodosCompletos()
                .Where(p => p.DeletedAt is null)
                .ToList();

            _repo.EliminarTodo();

            foreach (Producto producto in productos)
            {
                _syncQueue?.RegistrarProducto(producto);
            }
        }

        public void BorrarTodo(Guid seccionId)
        {
            List<Producto> productos = _repo.ObtenerTodosCompletos()
                .Where(p => p.SeccionId == seccionId && p.DeletedAt is null)
                .ToList();

            _repo.EliminarTodo(seccionId);

            foreach (Producto producto in productos)
            {
                _syncQueue?.RegistrarProducto(producto);
            }
        }

        public List<Producto> ObtenerProductos(Guid seccionId) => _repo.ObtenerPorSeccion(seccionId);

        public List<Producto> ObtenerTodos() => _repo.ObtenerTodos();

        public List<Producto> ObtenerTodosCompletos() => _repo.ObtenerTodosCompletos();

        public Producto? ModificarProducto(Producto producto, string? newNombre, int? newCantidad, Guid? newSeccion)
        {
            if (producto is null)
                throw new ArgumentNullException(nameof(producto));

            bool modificado = false;

            if (newNombre != null)
            {
                if (string.IsNullOrWhiteSpace(newNombre))
                {
                    throw new ArgumentException("Este campo no puede estar vacío. Por favor introduzca el nombre del producto.");
                }

                producto.Nombre = newNombre.Trim();

                modificado = true;
            }

            if (newCantidad != null)
            {
                if (newCantidad <= 0)
                {
                    throw new ArgumentException("La cantidad debe ser mayor que 0.");
                }

                producto.Cantidad = newCantidad.Value;

                modificado = true;
            }

            if (newSeccion != null)
            {
                producto.SeccionId = newSeccion.Value;

                modificado = true;
            }

            if (modificado)
            {
                producto.UpdatedAt = DateTime.UtcNow;

                /*
                 * Si un producto que estaba marcado como
                 * eliminado vuelve a modificarse, deja de
                 * estar eliminado.
                 */
                producto.DeletedAt = null;
                _syncQueue?.RegistrarProducto(producto);
            }

            return producto;
        }

        public void Guardar() => _repo.Guardar();

        public void Cargar() => _repo.Cargar();
    }
}