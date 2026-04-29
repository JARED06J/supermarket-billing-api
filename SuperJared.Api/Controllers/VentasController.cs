using Microsoft.AspNetCore.Mvc;
using SuperJared.Application.Interfaces.Services;

namespace SuperJared.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VentasController : ControllerBase
    {
        private readonly IFacturaService _service;
        public VentasController(IFacturaService facturaService) 
        {
            _service = facturaService;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerFacturas()
        {
            try
            {
                var data = await _service.ObtenerFacturas();
                return Ok(data);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { error = ex.Message});
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message});
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Error interno: {ex.Message}"});
            }

        }
    }
}
