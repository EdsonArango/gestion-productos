using Microsoft.AspNetCore.Mvc;

namespace GestionProductos.Api.Controllers
{
    public class ProductosController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
