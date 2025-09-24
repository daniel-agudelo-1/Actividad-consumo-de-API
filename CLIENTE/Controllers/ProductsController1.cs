using CLIENTE.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CLIENTE.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ProductoService _productoService;

        public ProductsController(ProductoService productoService)
        {
            _productoService = productoService;
        }

        public async Task<IActionResult> Index()
        {
            var productos = await _productoService.GetProductosAsync();
            return View(productos);
        }
    }
}
