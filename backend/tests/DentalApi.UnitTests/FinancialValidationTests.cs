using System.ComponentModel.DataAnnotations;
using DentalApi.Application.DTOs.Financial;
using Xunit;

namespace DentalApi.UnitTests;

public class FinancialValidationTests
{
    [Fact]
    public void ValorNegativo_DeveFalharNaValidacao()
    {
        var dto = new CreateTransactionDTO
        {
            Description = "Limpeza",
            Value = -100,
            Type = "Receivable"
        };

        var resultados = new List<ValidationResult>();

        var valido = Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            resultados,
            validateAllProperties: true
        );

        Assert.False(valido);
        Assert.Contains(resultados,
            r => r.MemberNames.Contains("Value"));
    }

    [Fact]
    public void TipoInvalido_DeveFalharNaValidacao()
    {
        var dto = new CreateTransactionDTO
        {
            Description = "Limpeza",
            Value = 150,
            Type = "Invalid"
        };

        var resultados = new List<ValidationResult>();

        var valido = Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            resultados,
            validateAllProperties: true
        );

        Assert.False(valido);
        Assert.Contains(resultados,
            r => r.MemberNames.Contains("Type"));
    }
}