using Microsoft.AspNetCore.Mvc;
using SuperJared.Application.DTOs;
using SuperJared.Application.Interfaces.Services;

namespace SuperJared.Api.Controllers
{
    [ApiController]
    [Route("api/{controller}")]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoService _service;

        public ProductosController(IProductoService service){
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerProductos()
        {
            try
            {
                var data = await _service.ObtenerProductos();
                return Ok(data);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { error = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Error interno: {ex.Message}" });
            }
        }
        [HttpPost]
        public async Task<IActionResult> CrearProducto([FromBody] ProductoDto producto)
        {
            try
            {
                await _service.CrearProductos(producto);
                return Ok(new {message = "Producto Creado exitosamente." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new {error = ex.Message});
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
                return StatusCode(500, new { error = $"Error interno: {ex.Message}" });
            }
        }
    }
}
