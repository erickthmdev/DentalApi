using DentalApi.Application.DTOs.Auth;
using DentalApi.Application.DTOs.User;

namespace DentalApi.Application.Services.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDTO?> LoginAsync(LoginRequestDTO dto);
    Task<UserResponseDTO> RegisterAsync(RegisterRequestDTO dto);
    Task<UserResponseDTO?> GetByIdAsync(Guid id);
    Task<IEnumerable<UserResponseDTO>> GetAllAsync();
}
