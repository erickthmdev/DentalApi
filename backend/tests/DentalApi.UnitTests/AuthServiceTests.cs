using DentalApi.Application.DTOs.Auth;
using DentalApi.Domain.Entities;
using DentalApi.Application.Repositories;
using DentalApi.Application.Services.Implementations;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;

namespace DentalApi.UnitTests;

public class AuthServiceTests
{
    [Fact]
    public async Task LoginComSenhaIncorreta_DeveFalhar()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "dentista@teste.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("SenhaCorreta123"),
            IsActive = true
        };

        var repository = new Mock<IUserRepository>();

        repository.Setup(r => r.GetByEmailAsync(user.Email))
            .ReturnsAsync(user);

        var configuration = new Mock<IConfiguration>();

        var service = new AuthService(
            repository.Object,
            configuration.Object
        );

        var dto = new LoginRequestDTO
        {
            Email = user.Email,
            Password = "SenhaErrada123"
        };

        var resultado = await service.LoginAsync(dto);

        Assert.NotNull(resultado);
        Assert.False(resultado.Success);
        Assert.Equal(401, resultado.StatusCode);
        Assert.True(string.IsNullOrEmpty(resultado.Token));
    }
}