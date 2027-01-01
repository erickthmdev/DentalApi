namespace DentalApi.Application.DTOs.Financial;

public class FinancialSummaryDto
{
    public decimal TotalReceivable { get; set; }
    public decimal TotalReceived { get; set; }
    public decimal TotalPayable { get; set; }
    public decimal TotalPaid { get; set; }
    public decimal Balance { get; set; }
}
