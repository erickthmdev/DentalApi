using DentalApi.Application.DTOs.Financial;
using DentalApi.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace DentalApi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FinancialController : ControllerBase
{
    private readonly IFinancialService _financialService;
    private readonly ILogger<FinancialController> _logger;

    public FinancialController(IFinancialService financialService, ILogger<FinancialController> logger)
    {
        _financialService = financialService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var transactions = await _financialService.GetAllAsync();
            return Ok(transactions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar transações financeiras");
            return StatusCode(500, new { message = "Ocorreu um erro interno" });
        }
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        try
        {
            var summary = await _financialService.GetSummaryAsync();
            return Ok(new
            {
                totalReceivable = summary.TotalReceivable,
                totalReceived = summary.TotalReceived,
                totalPayable = summary.TotalPayable,
                totalPaid = summary.TotalPaid,
                balance = summary.Balance,
                totalReceivableFormatted = summary.TotalReceivable.ToString("C"),
                totalReceivedFormatted = summary.TotalReceived.ToString("C"),
                totalPayableFormatted = summary.TotalPayable.ToString("C"),
                totalPaidFormatted = summary.TotalPaid.ToString("C"),
                balanceFormatted = summary.Balance.ToString("C")
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao obter resumo financeiro");
            return StatusCode(500, new { message = "Ocorreu um erro interno" });
        }
    }

    [HttpGet("patient/{patientId}")]
    public async Task<IActionResult> GetByPatient(Guid patientId)
    {
        try
        {
            var transactions = await _financialService.GetByPatientAsync(patientId);
            return Ok(transactions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar transações do paciente {PatientId}", patientId);
            return StatusCode(500, new { message = "Ocorreu um erro interno" });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTransactionDTO request)
    {
        try
        {
            var result = await _financialService.CreateAsync(request);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar transação financeira");
            return StatusCode(500, new { message = $"Erro ao criar transação: {ex.Message}" });
        }
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] string status)
    {
        try
        {
            var result = await _financialService.UpdateStatusAsync(id, status);
            if (result == null)
                return NotFound(new { message = "Transação não encontrada." });

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao atualizar status da transação {Id}", id);
            return StatusCode(500, new { message = $"Erro ao atualizar status: {ex.Message}" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var deleted = await _financialService.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { message = "Transação não encontrada." });

            return Ok(new { message = "Transação removida com sucesso" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao remover transação {Id}", id);
            return StatusCode(500, new { message = "Ocorreu um erro interno" });
        }
    }
}
