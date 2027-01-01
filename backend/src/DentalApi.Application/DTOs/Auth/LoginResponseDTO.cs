using DentalApi.Application.DTOs.User;

namespace DentalApi.Application.DTOs.Auth;

public class LoginResponseDTO
{
    public bool Success { get; set; } = true;
    public string? Token { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public UserResponseDTO? User { get; set; }
    public string? Message { get; set; }
    public string? Field { get; set; }
    public int? StatusCode { get; set; }
}