using DentalApi.Models;
using DentalApi.DTOs.Patient;

namespace DentalApi.Repositories.Interfaces;

public interface IPatientRepository : IRepository<Patient>
{
    Task<Patient?> GetByIdWithDetailsAsync(Guid id);
    Task<IEnumerable<Patient>> SearchAsync(string term);
    Task<Patient?> GetByCpfAsync(string cpf);
    Task<int> GetTotalAppointmentsAsync(Guid patientId);
    Task<decimal> GetTotalSpentAsync(Guid patientId);
    Task<List<PatientResponseDTO>> GetSummariesAsync(string? search);
}
