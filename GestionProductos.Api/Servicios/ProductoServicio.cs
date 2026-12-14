using GestionProductos.Api.Modelos;

namespace GestionProductos.Api.Servicios;

public class ProductoServicio : IProductoServicio
{
    public const decimal TasaIgv = 0.19m;
    private readonly List<Producto> _productos = [];
    private readonly object _candado = new();
    private int _siguienteId = 1;

    public IReadOnlyList<Producto> Listar()
    {
        lock (_candado)
        {
            return _productos.OrderBy(p => p.Nombre).ToList();
        }
    }

    public Producto? ObtenerPorId(int id)
    {
        lock (_candado)
        {
            return _productos.FirstOrDefault(p => p.Id == id);
        }
    }

    public Producto Registrar(Producto producto)
    {
        if (string.IsNullOrWhiteSpace(producto.Nombre))
            throw new ArgumentException("El nombre es obligatorio.");
        if (producto.Precio <= 0)
            throw new ArgumentException("El precio debe ser mayor que cero.");
        if (producto.Stock < 0)
            throw new ArgumentException("El stock no puede ser negativo.");

        lock (_candado)
        {
            var nombre = producto.Nombre.Trim();
            if (_productos.Any(p => p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Ya existe un producto llamado {nombre}.");

            producto.Id = _siguienteId++;
            producto.Nombre = nombre;
            _productos.Add(producto);
            return producto;
        }
    }

    // Paso 7: entradas (cantidad positiva) y salidas (cantidad negativa) de stock
    public Producto AjustarStock(int id, int cantidad)
    {
        lock (_candado)
        {
            var producto = _productos.FirstOrDefault(p => p.Id == id)
                ?? throw new KeyNotFoundException($"No existe el producto con Id {id}.");

            if (producto.Stock + cantidad < 0)
                throw new InvalidOperationException($"Stock insuficiente: hay {producto.Stock} unidades.");

            producto.Stock += cantidad;
            return producto;
        }
    }

    public static decimal CalcularPrecioConIgv(decimal precio) =>
        Math.Round(precio * (1 + TasaIgv), 2);
}
