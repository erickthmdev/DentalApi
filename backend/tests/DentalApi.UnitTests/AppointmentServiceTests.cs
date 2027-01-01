using AutoMapper;
using DentalApi.Application.Repositories;
using DentalApi.Application.Services.Implementations;
using Moq;
using Xunit;

namespace DentalApi.UnitTests;

public class AppointmentServiceTests
{
    [Fact]
    public async Task AtualizarStatusInvalido_DeveGerarErro()
    {
        var repository = new Mock<IAppointmentRepository>();
        var mapper = new Mock<IMapper>();

        var service = new AppointmentService(
            repository.Object,
            mapper.Object
        );

        var erro = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.UpdateStatusAsync(Guid.NewGuid(), "Banana")
        );

        Assert.Contains("inválido", erro.Message);
        repository.VerifyNoOtherCalls();
    }
}