namespace PayWise.Server.Dtos.Transaction;

public class TransactionDto
{
    public int TransactionId { get; set; }
    public DateOnly TransactionDate { get; set; }
    public DateOnly PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public int? WalletId { get; set; }
    public string? TransactionTypeName { get; set; } // Incluindo o nome para clareza
}