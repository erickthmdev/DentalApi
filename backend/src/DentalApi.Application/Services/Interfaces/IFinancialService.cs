using DentalApi.Application.DTOs.Financial;

namespace DentalApi.Application.Services.Interfaces;

public interface IFinancialService
{
    Task<IEnumerable<TransactionResponseDTO>> GetAllAsync();
    Task<IEnumerable<TransactionResponseDTO>> GetByPatientAsync(Guid patientId);
    Task<TransactionResponseDTO> CreateAsync(CreateTransactionDTO dto);
    Task<FinancialSummaryDto> GetSummaryAsync();
    Task<TransactionResponseDTO?> UpdateStatusAsync(Guid id, string status);
    Task<bool> DeleteAsync(Guid id);
}