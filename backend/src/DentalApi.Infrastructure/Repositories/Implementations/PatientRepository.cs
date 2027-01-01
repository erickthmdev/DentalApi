using DentalApi.Infrastructure.Data;
using DentalApi.Domain.Entities;
using DentalApi.Application.Repositories;
using Microsoft.EntityFrameworkCore;
using DentalApi.Application.DTOs.Patient;

namespace DentalApi.Infrastructure.Repositories;

public class PatientRepository : Repository<Patient>, IPatientRepository
{
    public PatientRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Patient?> GetByIdWithDetailsAsync(Guid id)
    {
        return await Query
            .Include(p => p.Appointments)
            .Include(p => p.FinancialTransactions)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Patient>> SearchAsync(string term)
    {
        var lowered = (term ?? string.Empty).ToLower();

        return await Query
            .Where(p =>
                p.Name.ToLower().Contains(lowered) ||
                (p.CPF != null && p.CPF.ToLower().Contains(lowered)) ||
                p.Phone.ToLower().Contains(lowered))
            .ToListAsync();
    }

    public async Task<Patient?> GetByCpfAsync(string cpf)
    {
        return await Query.FirstOrDefaultAsync(p => p.CPF == cpf);
    }

    public async Task<int> GetTotalAppointmentsAsync(Guid patientId)
    {
        return await _context.Appointments
            .CountAsync(a => a.PatientId == patientId);
    }

    public async Task<decimal> GetTotalSpentAsync(Guid patientId)
    {
        return await _context.FinancialTransactions
            .Where(f => f.PatientId == patientId
                && f.Status == "Paid"
                && f.Type == "Receivable")
            .SumAsync(f => f.Value);
    }

    public async Task<List<PatientResponseDTO>> GetSummariesAsync(
     string? search)
    {
        var query = _context.Patients.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var lowered = search.ToLower();

            query = query.Where(p =>
                p.Name.ToLower().Contains(lowered) ||
                (p.CPF != null && p.CPF.ToLower().Contains(lowered)) ||
                p.Phone.ToLower().Contains(lowered));
        }

        return await query
            .OrderBy(p => p.Name)
            .Select(p => new PatientResponseDTO
            {
                Id = p.Id,
                Name = p.Name,
                BirthDate = p.BirthDate,
                Phone = p.Phone,
                Email = p.Email,
                CPF = p.CPF,
                RG = p.RG,
                Address = p.Address,
                City = p.City,
                State = p.State,
                Insurance = p.Insurance,
                InsuranceNumber = p.InsuranceNumber,
                MedicalHistory = p.MedicalHistory,
                Allergies = p.Allergies,
                Medications = p.Medications,
                Observations = p.Observations,
                Photo = p.Photo,
                CreatedAt = p.CreatedAt,

                TotalAppointments = p.Appointments.Count(),

                TotalSpent = p.FinancialTransactions
                    .Where(f => f.Status == "Paid"
                        && f.Type == "Receivable")
                    .Sum(f => (decimal?)f.Value) ?? 0m
            })
            .ToListAsync();
    }
}
