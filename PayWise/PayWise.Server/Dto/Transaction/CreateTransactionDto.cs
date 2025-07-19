using System.ComponentModel.DataAnnotations;
using PayWise.Server.Models;

namespace PayWise.Server.Dtos.Transaction;

public class CreateTransactionDto
{
    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
    public decimal Amount { get; set; }

    public int? RecipientWalletId { get; set; }

    [Required]
    public TransactionType TransactionType { get; set; }
}
