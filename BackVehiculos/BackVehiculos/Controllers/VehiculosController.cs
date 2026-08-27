using BackVehiculos.Models;
using BackVehiculos.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BackVehiculos.Controllers
{
    [Route("api/vehiculos")]
    [ApiController]
    public class VehiculosController : ControllerBase
    {
        private readonly IVehiculoService _vehiculoService;

        public VehiculosController(IVehiculoService vehiculoService)
        {
            _vehiculoService = vehiculoService;
        }

   
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> ListarVehiculos()
        {
            var productos = await _vehiculoService.ListarVehiculos();

            return Ok(productos);
        }


        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            try
            {
                var vehiculos = await _vehiculoService.ObtenerPorID(id);

                return Ok(vehiculos);
            }
            catch (Exception ex)
            {
                return NotFound(new
                {
                    mensaje = ex.Message
                });
            }
        }


        
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GuardarVehiculo([FromBody] Vehiculos vehiculos)
        {
            var vehiculoGuardado =
                await _vehiculoService.GuardarVehiculos(vehiculos);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = vehiculoGuardado.Id },
                vehiculoGuardado
            );
        }


       
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ActualizarVehiculo(
            int id,
            [FromBody] Vehiculos vehiculos)
        {
            try
            {
                var vehiculoActualizado =
                    await _vehiculoService.ActualizarVehiculo(id, vehiculos);

                return Ok(vehiculoActualizado);
            }
            catch (Exception ex)
            {
                return NotFound(new
                {
                    mensaje = ex.Message
                });
            }
        }


        [HttpPatch("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ActualizarParcial(
            int id,
            [FromBody] Vehiculos vehiculos)
        {
            try
            {
                var vehiculoActualizado =
                    await _vehiculoService.ActualizarParcial(id, vehiculos);

                return Ok(vehiculoActualizado);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    mensaje = ex.Message
                });
            }
        }



        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> EliminarVehiculo(int id)
        {
            var eliminado =
                await _vehiculoService.EliminarVehiculos(id);

            if (!eliminado)
            {
                return NotFound(new
                {
                    mensaje = "El vehiculo no existe"
                });
            }

            return Ok(new
            {
                mensaje = "Vehiculo eliminado correctamente"
            });
        }


        // DELETE lógico: api/producto/logico/5
        [HttpDelete("logico/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> EliminarLogico(int id)
        {
            var eliminado =
                await _vehiculoService.EliminarLogico(id);

            if (!eliminado)
            {
                return NotFound(new
                {
                    mensaje = "El vehiculo no existe"
                });
            }

            return Ok(new
            {
                mensaje = "Vehiculo eliminado lógicamente"
            });
        }
    }
}
