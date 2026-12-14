using GestionProductos.Api.Modelos;
using GestionProductos.Api.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace GestionProductos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController(IProductoServicio servicio) : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyList<Producto>> Listar() => Ok(servicio.Listar());

    [HttpGet("{id:int}")]
    public ActionResult<Producto> Obtener(int id)
    {
        var producto = servicio.ObtenerPorId(id);
        return producto is null ? NotFound() : Ok(producto);
    }

    [HttpPost]
    public ActionResult<Producto> Registrar(Producto producto)
    {
        try
        {
            var creado = servicio.Registrar(producto);
            return CreatedAtAction(nameof(Obtener), new { id = creado.Id }, creado);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPatch("{id:int}/stock")]
    public ActionResult<Producto> AjustarStock(int id, AjusteStockDto ajuste)
    {
        try
        {
            return Ok(servicio.AjustarStock(id, ajuste.Cantidad));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
