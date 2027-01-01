using DentalApi.Application.DTOs.Odontogram;

namespace DentalApi.Application.Services.Interfaces;

public interface IOdontogramService
{
    Task<OdontogramResponseDTO> GetPatientOdontogramAsync(Guid patientId);
    Task<ToothSurfaceResponseDTO> AddSurfaceAsync(ToothSurfaceRequestDTO dto);
    Task<ToothSurfaceResponseDTO?> UpdateSurfaceAsync(Guid id, ToothSurfaceRequestDTO dto);
    Task<bool> DeleteSurfaceAsync(Guid id);
    Task<IEnumerable<ToothSurfaceResponseDTO>> GetHistoryAsync(Guid patientId, int limit = 50);
}