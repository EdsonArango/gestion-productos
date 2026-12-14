using GestionProductos.Api.Modelos;
using GestionProductos.Api.Servicios;

namespace GestionProductos.Tests;

public class ProductoServicioTests
{
    private readonly ProductoServicio _servicio = new();

    private Producto RegistrarTeclado() =>
        _servicio.Registrar(new Producto { Nombre = "Teclado", Precio = 50m, Stock = 20 });

    [Fact]
    public void Registrar_ProductoValido_AsignaIdYLoGuarda()
    {
        var producto = RegistrarTeclado();
        Assert.Equal(1, producto.Id);
        Assert.Single(_servicio.Listar());
    }

    [Fact]
    public void Registrar_SinNombre_LanzaArgumentException()
    {
        var producto = new Producto { Nombre = "", Precio = 10m, Stock = 1 };
        Assert.Throws<ArgumentException>(() => _servicio.Registrar(producto));
    }

    [Fact]
    public void Registrar_PrecioCero_LanzaArgumentException()
    {
        var producto = new Producto { Nombre = "Mouse", Precio = 0m, Stock = 1 };
        Assert.Throws<ArgumentException>(() => _servicio.Registrar(producto));
    }

    [Fact]
    public void Registrar_StockNegativo_LanzaArgumentException()
    {
        var producto = new Producto { Nombre = "Monitor", Precio = 500m, Stock = -1 };
        Assert.Throws<ArgumentException>(() => _servicio.Registrar(producto));
    }

    [Fact]
    public void Registrar_NombreDuplicado_LanzaInvalidOperationException()
    {
        RegistrarTeclado();
        var duplicado = new Producto { Nombre = "teclado", Precio = 60m, Stock = 5 };
        Assert.Throws<InvalidOperationException>(() => _servicio.Registrar(duplicado));
    }

    [Fact]
    public void CalcularPrecioConIgv_Precio100_Devuelve118()
    {
        Assert.Equal(118.00m, ProductoServicio.CalcularPrecioConIgv(100m));
    }

    [Fact]
    public void AjustarStock_Entrada_AumentaStock()
    {
        var producto = RegistrarTeclado();
        var actualizado = _servicio.AjustarStock(producto.Id, 5);
        Assert.Equal(25, actualizado.Stock);
    }

    [Fact]
    public void AjustarStock_Salida_DisminuyeStock()
    {
        var producto = RegistrarTeclado();
        var actualizado = _servicio.AjustarStock(producto.Id, -5);
        Assert.Equal(15, actualizado.Stock);
    }

    [Fact]
    public void AjustarStock_SalidaMayorAlStock_LanzaInvalidOperationException()
    {
        var producto = RegistrarTeclado();
        Assert.Throws<InvalidOperationException>(() => _servicio.AjustarStock(producto.Id, -100));
        Assert.Equal(20, producto.Stock);
    }

    [Fact]
    public void AjustarStock_ProductoInexistente_LanzaKeyNotFoundException()
    {
        Assert.Throws<KeyNotFoundException>(() => _servicio.AjustarStock(99, 1));
    }
}
