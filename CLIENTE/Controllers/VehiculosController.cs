using CLIENTE.Services;
using Microsoft.AspNetCore.Mvc;

namespace CLIENTE.Controllers
{
    public class VehiculosController : Controller
    {
        private readonly VehiculoService _vehiculoService;

        public VehiculosController(VehiculoService vehiculoService)
        {
            _vehiculoService = vehiculoService;
        }

        public async Task<IActionResult> Index()
        {
            var marcas = await _vehiculoService.GetMarcasAsync();
            return View(marcas); // Esto pasa los datos a Views/Vehiculos/Index.cshtml
        }
    }
}
