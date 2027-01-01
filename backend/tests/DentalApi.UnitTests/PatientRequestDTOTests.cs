using System.ComponentModel.DataAnnotations;
using DentalApi.Application.DTOs.Patient;
using Xunit;

namespace DentalApi.UnitTests;

public class PatientRequestDTOTests
{
    [Fact]
    public void CadastroSemNomeETelefone_DeveFalharNaValidacao()
    {
        var paciente = new PatientRequestDTO
        {
            Name = "",
            Phone = ""
        };

        var resultados = new List<ValidationResult>();

        var contexto = new ValidationContext(paciente);

        var valido = Validator.TryValidateObject(
            paciente,
            contexto,
            resultados,
            validateAllProperties: true
        );

        Assert.False(valido);
        Assert.Contains(resultados, r => r.MemberNames.Contains("Name"));
        Assert.Contains(resultados, r => r.MemberNames.Contains("Phone"));
    }

    [Fact]
    public void CadastroComNomeETelefone_DeveSerValido()
    {
        var paciente = new PatientRequestDTO
        {
            Name = "Paciente Teste",
            Phone = "11999999999"
        };

        var resultados = new List<ValidationResult>();

        var valido = Validator.TryValidateObject(
            paciente,
            new ValidationContext(paciente),
            resultados,
            validateAllProperties: true
        );

        Assert.True(valido);
    }
}