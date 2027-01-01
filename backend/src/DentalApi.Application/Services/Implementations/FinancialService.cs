using DentalApi.Application.Services.Interfaces;
using DentalApi.Application.Repositories;
using AutoMapper;
using DentalApi.Application.DTOs.Financial;
using DentalApi.Domain.Entities;

namespace DentalApi.Application.Services.Implementations;

public class FinancialService : IFinancialService
{
    private readonly IFinancialRepository _repository;
    private readonly IPatientRepository _patientRepository;
    private readonly IMapper _mapper;

    public FinancialService(IFinancialRepository repository, IPatientRepository patientRepository, IMapper mapper)
    {
        _repository = repository;
        _patientRepository = patientRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<TransactionResponseDTO>> GetAllAsync()
    {
        var transactions = await _repository.GetRecentAsync(50);
        return _mapper.Map<IEnumerable<TransactionResponseDTO>>(transactions);
    }

    public async Task<IEnumerable<TransactionResponseDTO>> GetByPatientAsync(Guid patientId)
    {
        var transactions = await _repository.GetByPatientAsync(patientId);
        return _mapper.Map<IEnumerable<TransactionResponseDTO>>(transactions);
    }

    public async Task<TransactionResponseDTO> CreateAsync(CreateTransactionDTO dto)
    {
        var patientExists = await _patientRepository.GetByIdAsync(dto.PatientId) is not null;
        if (!patientExists)
            throw new InvalidOperationException("Paciente não encontrado.");

        var transaction = _mapper.Map<FinancialTransaction>(dto);
        transaction.Status = "Pending";
        transaction.CreatedAt = DateTime.UtcNow;
        await _repository.AddAsync(transaction);
        await _repository.SaveChangesAsync();
        return _mapper.Map<TransactionResponseDTO>(transaction);
    }

    public async Task<FinancialSummaryDto> GetSummaryAsync()
    {
        var totalReceivable = await _repository.GetTotalByTypeAndStatusAsync("Receivable", "Pending");
        var totalReceived = await _repository.GetTotalByTypeAndStatusAsync("Receivable", "Paid");
        var totalPayable = await _repository.GetTotalByTypeAndStatusAsync("Payable", "Pending");
        var totalPaid = await _repository.GetTotalByTypeAndStatusAsync("Payable", "Paid");

        return new FinancialSummaryDto
        {
            TotalReceivable = totalReceivable,
            TotalReceived = totalReceived,
            TotalPayable = totalPayable,
            TotalPaid = totalPaid,
            Balance = totalReceivable + totalReceived - totalPayable - totalPaid
        };
    }

    public async Task<TransactionResponseDTO?> UpdateStatusAsync(Guid id, string status)
    {
        var transaction = await _repository.GetByIdAsync(id);
        if (transaction == null)
            return null;

        transaction.Status = status;
        _repository.Update(transaction);
        await _repository.SaveChangesAsync();

        return _mapper.Map<TransactionResponseDTO>(transaction);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var transaction = await _repository.GetByIdAsync(id);
        if (transaction == null)
            return false;

        transaction.IsDeleted = true;
        transaction.DeletedAt = DateTime.UtcNow;
        _repository.Update(transaction);
        await _repository.SaveChangesAsync();

        return true;
    }
}