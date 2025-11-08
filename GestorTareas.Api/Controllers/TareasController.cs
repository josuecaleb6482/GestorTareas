using GestorTareas.Domain.Interfaces;
using GestorTareas.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace GestorTareas.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TareasController : ControllerBase
    {
        private readonly ITareasService _tareasService;
        private readonly ILogger<TareasController> _logger;

        public TareasController(ITareasService tareasService, ILogger<TareasController> logger)
        {
            _tareasService = tareasService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var resultado = await _tareasService.ListarAsync();
            return resultado.Success ? Ok(resultado.Data) : StatusCode(500, resultado.Message);
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearTareaRequest request)
        {
            // TODO: Usuario hardcodeado por ahora
            var usuario = "Sistema";
            var resultado = await _tareasService.CrearAsync(request, usuario);

            if (resultado.Success)
                return CreatedAtAction(nameof(Listar), new { id = resultado.Data }, resultado.Data);

            return StatusCode(500, resultado.Message);
        }

        [HttpPut("{id}/estado")]
        public async Task<IActionResult> ActualizarEstado(Guid id, [FromBody] ActualizarEstadoRequest request)
        {
            var usuario = "Sistema";
            var resultado = await _tareasService.ActualizarEstadoAsync(id, request, usuario);

            if (resultado.Success)
                return NoContent();

            return resultado.Message.Contains("modificada")
                ? Conflict(resultado.Message)
                : StatusCode(500, resultado.Message);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(Guid id)
        {
            _logger.LogInformation("Intentando eliminar tarea con ID: {TareaId}", id);
            var usuario = "Sistema";
            var resultado = await _tareasService.EliminarAsync(id, usuario);

            _logger.LogInformation("Resultado de eliminación - Success: {Success}, Message: {Message}", resultado.Success, resultado.Message);

            if (resultado.Success)
            {
                _logger.LogInformation("Tarea eliminada exitosamente");
                return NoContent();
            }

            _logger.LogWarning("Error al eliminar tarea: {Message}", resultado.Message);

            return resultado.Message.Contains("no existe")
                ? NotFound(resultado.Message)
                : StatusCode(500, resultado.Message);
        }

        [HttpGet("{id}/historico")]
        public async Task<IActionResult> ObtenerHistorico(Guid id)
        {
            _logger.LogInformation("Obteniendo historial de tarea con ID: {TareaId}", id);
            var resultado = await _tareasService.ObtenerHistoricoAsync(id);

            if (resultado.Success)
            {
                return Ok(resultado.Data);
            }

            return StatusCode(500, resultado.Message);
        }

        [HttpGet("estados")]
        public async Task<IActionResult> ListarEstados()
        {
            var resultado = await _tareasService.ListarEstadosAsync();

            return resultado.Success ? Ok(resultado.Data) : StatusCode(500, resultado.Message);
        }
    }
}
