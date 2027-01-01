using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using DentalApi.Application.DTOs.Odontogram;
using DentalApi.Application.Services.Interfaces;

namespace DentalApi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OdontogramController : ControllerBase
{
    private readonly IOdontogramService _odontogramService;
    private readonly ILogger<OdontogramController> _logger;

    public OdontogramController(IOdontogramService odontogramService, ILogger<OdontogramController> logger)
    {
        _odontogramService = odontogramService;
        _logger = logger;
    }

    [HttpGet("patient/{patientId}")]
    public async Task<IActionResult> GetPatientOdontogram(Guid patientId)
    {
        try
        {
            var odontogram = await _odontogramService.GetPatientOdontogramAsync(patientId);
            return Ok(odontogram.Surfaces);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar odontograma do paciente {PatientId}", patientId);
            return StatusCode(500, new { message = $"Erro: {ex.Message}" });
        }
    }

    [HttpPost("surface")]
    public async Task<IActionResult> AddSurface([FromBody] ToothSurfaceRequestDTO dto)
    {
        try
        {
            var responseDto = await _odontogramService.AddSurfaceAsync(dto);
            return Ok(responseDto);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao adicionar superfície do odontograma");
            return StatusCode(500, new { message = $"Erro: {ex.Message}" });
        }
    }

    [HttpPut("surface/{id}")]
    public async Task<IActionResult> UpdateSurface(Guid id, [FromBody] ToothSurfaceRequestDTO dto)
    {
        try
        {
            var responseDto = await _odontogramService.UpdateSurfaceAsync(id, dto);
            if (responseDto == null)
                return NotFound();

            return Ok(responseDto);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao atualizar superfície {Id}", id);
            return StatusCode(500, new { message = $"Erro ao atualizar: {ex.Message}" });
        }
    }

    [HttpDelete("surface/{id}")]
    public async Task<IActionResult> DeleteSurface(Guid id)
    {
        try
        {
            var deleted = await _odontogramService.DeleteSurfaceAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao deletar superfície {Id}", id);
            return StatusCode(500, new { message = $"Erro ao deletar: {ex.Message}" });
        }
    }

    [HttpGet("patient/{patientId}/history")]
    public async Task<IActionResult> GetHistory(Guid patientId, [FromQuery] int limit = 50)
    {
        try
        {
            var history = await _odontogramService.GetHistoryAsync(patientId, limit);
            return Ok(history);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar histórico do paciente {PatientId}", patientId);
            return StatusCode(500, new { message = $"Erro: {ex.Message}" });
        }
    }
}
