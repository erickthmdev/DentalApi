using System.ComponentModel.DataAnnotations;

namespace DentalApi.Application.DTOs.Financial;

public class CreateTransactionDTO
{
    public Guid PatientId { get; set; }
    public Guid? DentistId { get; set; }
    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [StringLength(200, ErrorMessage = "A descrição deve ter até 200 caracteres.")]
    public string Description { get; set; } = string.Empty;
    [Range(typeof(decimal), "0.01", "9999999999999999.9", 
    ParseLimitsInInvariantCulture =true,
    ErrorMessage ="O valor da transação deve ser um número positivo." )]
    public decimal Value { get; set; }
    [Required(ErrorMessage = "O tipo é obrigatório.")]
    [RegularExpression("^(Receivable|Payable)$",
    ErrorMessage = "O tipo deve ser Receivable ou Payable.")]
    public string Type { get; set; } = "Receivable";
    public DateTime DueDate { get; set; }
    public string? PaymentMethod { get; set; }
    public string? Category { get; set; }
    public string? Notes { get; set; }
    public int Installments { get; set; } = 1;
}