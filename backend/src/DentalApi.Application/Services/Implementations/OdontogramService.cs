using DentalApi.Application.Services.Interfaces;
using DentalApi.Application.Repositories;
using AutoMapper;
using DentalApi.Application.DTOs.Odontogram;
using DentalApi.Domain.Entities;

namespace DentalApi.Application.Services.Implementations;

public class OdontogramService : IOdontogramService
{
    private readonly IToothSurfaceRepository _repository;
    private readonly IPatientRepository _patientRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public OdontogramService(IToothSurfaceRepository repository, IPatientRepository patientRepository, IUserRepository userRepository, IMapper mapper)
    {
        _repository = repository;
        _patientRepository = patientRepository;
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<OdontogramResponseDTO> GetPatientOdontogramAsync(Guid patientId)
    {
        var surfaces = await _repository.GetByPatientAsync(patientId);
        var result = new OdontogramResponseDTO
        {
            PatientId = patientId,
            Surfaces = _mapper.Map<IEnumerable<ToothSurfaceResponseDTO>>(surfaces).ToList()
        };
        return result;
    }

    public async Task<ToothSurfaceResponseDTO> AddSurfaceAsync(ToothSurfaceRequestDTO dto)
    {
        var patientExists = await _patientRepository.GetByIdAsync(dto.PatientId) is not null;
        if (!patientExists)
            throw new InvalidOperationException("Paciente não encontrado.");

        if (dto.DentistId.HasValue)
        {
            var dentistExists = await _userRepository.GetByIdAsync(dto.DentistId.Value) is not null;
            if (!dentistExists)
                throw new InvalidOperationException("Dentista não encontrado.");
        }

        var surface = _mapper.Map<ToothSurface>(dto);
        surface.Id = Guid.NewGuid();
        surface.CreatedAt = DateTime.UtcNow;

        DateTime? procedureDate = dto.ProcedureDate;
        if (procedureDate.HasValue && procedureDate.Value.Kind != DateTimeKind.Utc)
        {
            procedureDate = DateTime.SpecifyKind(procedureDate.Value, DateTimeKind.Utc);
        }
        surface.ProcedureDate = procedureDate;

        await _repository.AddAsync(surface);
        await _repository.SaveChangesAsync();

        var withDetails = await _repository.GetWithDetailsAsync(surface.Id);
        return _mapper.Map<ToothSurfaceResponseDTO>(withDetails);
    }

    public async Task<ToothSurfaceResponseDTO?> UpdateSurfaceAsync(Guid id, ToothSurfaceRequestDTO dto)
    {
        var surface = await _repository.GetByIdAsync(id);
        if (surface == null || surface.IsDeleted)
            return null;

        if (dto.PatientId != surface.PatientId)
        {
            var patientExists = await _patientRepository.GetByIdAsync(dto.PatientId) is not null;
            if (!patientExists)
                throw new InvalidOperationException("Paciente não encontrado.");
        }

        if (dto.DentistId.HasValue)
        {
            var dentistExists = await _userRepository.GetByIdAsync(dto.DentistId.Value) is not null;
            if (!dentistExists)
                throw new InvalidOperationException("Dentista não encontrado.");
        }

        _mapper.Map(dto, surface);
        surface.UpdatedAt = DateTime.UtcNow;

        DateTime? procedureDate = dto.ProcedureDate;
        if (procedureDate.HasValue && procedureDate.Value.Kind != DateTimeKind.Utc)
        {
            procedureDate = DateTime.SpecifyKind(procedureDate.Value, DateTimeKind.Utc);
        }
        surface.ProcedureDate = procedureDate;

        await _repository.SaveChangesAsync();

        var updated = await _repository.GetWithDetailsAsync(surface.Id);
        return _mapper.Map<ToothSurfaceResponseDTO>(updated);
    }

    public async Task<bool> DeleteSurfaceAsync(Guid id)
    {
        var surface = await _repository.GetByIdAsync(id);
        if (surface == null || surface.IsDeleted)
            return false;

        surface.IsDeleted = true;
        surface.DeletedAt = DateTime.UtcNow;
        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<ToothSurfaceResponseDTO>> GetHistoryAsync(Guid patientId, int limit = 50)
    {
        var history = await _repository.GetHistoryByPatientAsync(patientId, limit);
        return _mapper.Map<IEnumerable<ToothSurfaceResponseDTO>>(history);
    }
}