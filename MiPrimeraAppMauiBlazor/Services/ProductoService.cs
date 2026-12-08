using MiPrimeraAppMAUIBlazor.Class.Producto;

namespace MiPrimeraAppMauiBlazor.Services
{
    public class ProductoService
    {
        private List<ProductoListCLS> lista;

        public ProductoService()
        {
            lista = new List<ProductoListCLS>();
            lista.Add(new ProductoListCLS
            {
                IdProducto = 1,
                Nombre = "Laptop",
                Precio = 1200.50m,

            });
            lista.Add(new ProductoListCLS
            {
                IdProducto = 2,
                Nombre = "Mouse",
                Precio = 25.99m,
               
            });
            lista.Add(new ProductoListCLS
            {
                IdProducto = 3,
                Nombre = "Teclado",
                Precio = 45.00m,
            });

        }

        public async Task<List<ProductoListCLS>> ListarProductos()
        {
            return lista;
        }

        public void AgregarProducto(ProductoListCLS producto)
        {
            lista.Add(producto);
        }

        public void ActualizarProducto(ProductoListCLS producto)
        {
            var productoExistente = lista.FirstOrDefault(p => p.IdProducto == producto.IdProducto);
            if (productoExistente != null)
            {
                productoExistente.Nombre = producto.Nombre;
                productoExistente.Precio = producto.Precio;
            }
        }
    }
}