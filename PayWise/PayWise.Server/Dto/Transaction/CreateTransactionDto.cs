// Em /Dtos/Transaction/CreateTransactionDto.cs
using System.ComponentModel.DataAnnotations;

namespace PayWise.Server.Dtos.Transaction;

public class CreateTransactionDto
{
    [Required]
    public DateOnly TransactionDate { get; set; }

    [Required]
    public DateOnly PaymentDate { get; set; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
    public decimal Amount { get; set; }

    [Required]
    public int? WalletId { get; set; }

    [Required]
    public int? TransactionTypeId { get; set; }
}
