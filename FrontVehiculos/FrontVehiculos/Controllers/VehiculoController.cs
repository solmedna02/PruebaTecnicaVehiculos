using FrontVehiculos.Models;
using FrontVehiculos.Services;
using Microsoft.AspNetCore.Mvc;

namespace FrontVehiculos.Controllers
{
    public class VehiculoController : Controller
    {
        private readonly VehiculoService _service;

        public VehiculoController(
            VehiculoService vehiculoService)
        {
            _service = vehiculoService;
        }

        public async Task<IActionResult> Index()
        {
            var token =
                HttpContext.Session.GetString("Token");

            if (token == null)
            {
                return RedirectToAction(
                    "Login",
                    "Auth"
                );
            }

            var vehiculos =
                await _service.ListarVehiculos(token);

            return View(vehiculos);
        }

        //MOSTRAR FORMULARIO

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        
        [HttpPost]
        public async Task<IActionResult> Guardar(Vehiculos vehiculos)
        {
            var token = HttpContext.Session.GetString("Token");

            if (token == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var resultado =
                await _service.CrearVehiculos(vehiculos, token);

            if (!resultado)
            {
                ViewBag.Error = "No se pudo guardar el vehiculo";
                return View("Crear", vehiculos);
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var token = HttpContext.Session.GetString("Token");

            if (token == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var vehiculos =
                await _service.ObtenerPorId(id, token);

            if (vehiculos == null)
            {
                return NotFound();
            }

            return View(vehiculos);
        }

        [HttpPost]
        public async Task<IActionResult> Actualizar(Vehiculos vehiculos)
        {
            var token = HttpContext.Session.GetString("Token");

            if (token == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var resultado =
                await _service.EditarVehiculos(
                    vehiculos.Id,
                    vehiculos,
                    token
                );

            if (!resultado)
            {
                ViewBag.Error = "No se pudo actualizar el vehiculo";

                return View("Editar", vehiculos);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            var token = HttpContext.Session.GetString("Token");

            if (token == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var resultado =
                await _service.EliminarVehiculos(id, token);

            if (!resultado)
            {
                TempData["Error"] = "No se pudo eliminar el vehiculo";
            }

            return RedirectToAction("Index");
        }
    }
}
