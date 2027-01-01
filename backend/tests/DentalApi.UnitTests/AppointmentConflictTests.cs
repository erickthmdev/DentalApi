using AutoMapper;
using DentalApi.Application.DTOs.Appointment;
using DentalApi.Domain.Entities;
using DentalApi.Application.Repositories;
using DentalApi.Application.Services.Implementations;
using Moq;
using Xunit;

namespace DentalApi.UnitTests;

public class AppointmentConflictTests
{
    [Fact]
    public async Task CriarConsultaComConflito_DeveGerarErro()
    {
        var dentistId = Guid.NewGuid();
        var inicio = new DateTime(2030, 1, 10, 10, 0, 0, DateTimeKind.Utc);
        var fim = inicio.AddMinutes(60);

        var dto = new AppointmentRequestDTO
        {
            PatientId = Guid.NewGuid(),
            DentistId = dentistId,
            DateTime = inicio,
            DurationMinutes = 60
        };

        var appointment = new Appointment
        {
            DateTime = inicio,
            DurationMinutes = 60,
            DentistId = dentistId
        };

        var repository = new Mock<IAppointmentRepository>();
        var mapper = new Mock<IMapper>();

        mapper.Setup(m => m.Map<Appointment>(It.IsAny<object>()))
            .Returns(appointment);

        repository.Setup(r => r.HasConflictAsync(
                dentistId, inicio, fim, null))
            .ReturnsAsync(true);

        var service = new AppointmentService(
            repository.Object, mapper.Object);

        var erro = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateAsync(dto));

        Assert.Contains("não está disponível", erro.Message);

        repository.Verify(r => r.HasConflictAsync(
            dentistId, inicio, fim, null), Times.Once);

        repository.VerifyNoOtherCalls();
    }
}