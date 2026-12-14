using GestionProductos.Api.Modelos;

namespace GestionProductos.Api.Servicios;

public interface IProductoServicio
{
    IReadOnlyList<Producto> Listar();
    Producto? ObtenerPorId(int id);
    Producto Registrar(Producto producto);
    Producto AjustarStock(int id, int cantidad);
}
