using DniValidation.Application.Interfaces;
using DniValidation.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DniValidation.Api.Controllers
{
    [ApiController]
    [Route("api/v1/dni")]
    public class DniController : ControllerBase
    {
        private readonly IDniService _dniService;
        private readonly ILoggingService _loggingService;

        public DniController(IDniService dniService, ILoggingService loggingService)
        {
            _dniService = dniService;
            _loggingService = loggingService;
        }

        [HttpGet("{dni}")]
        public async Task<IActionResult> Get(string dni)
        {
            if (string.IsNullOrWhiteSpace(dni) || dni.Length != 8 || !dni.All(char.IsDigit))
                return BadRequest(new { message = "El DNI debe tener exactamente 8 dígitos numéricos." });

            var result = await _dniService.GetDniAsync(dni);

            if (!result.Success)
                return NotFound(new { message = result.Message ?? "DNI no encontrado." });

            // Registrar la consulta si hay un cliente autenticado
            if (HttpContext.Items["Client"] is ApiClient client)
            {
                await _loggingService.LogAsync(dni, client.Id);
            }

            return Ok(result);
        }
    }
}
