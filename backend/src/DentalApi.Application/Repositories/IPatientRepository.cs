using DentalApi.Domain.Entities;
using DentalApi.Application.DTOs.Patient;

namespace DentalApi.Application.Repositories;

public interface IPatientRepository : IRepository<Patient>
{
    Task<Patient?> GetByIdWithDetailsAsync(Guid id);
    Task<IEnumerable<Patient>> SearchAsync(string term);
    Task<Patient?> GetByCpfAsync(string cpf);
    Task<int> GetTotalAppointmentsAsync(Guid patientId);
    Task<decimal> GetTotalSpentAsync(Guid patientId);
    Task<List<PatientResponseDTO>> GetSummariesAsync(string? search);
}
