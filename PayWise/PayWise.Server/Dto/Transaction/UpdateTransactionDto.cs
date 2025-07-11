// Em /Dtos/Transaction/UpdateTransactionDto.cs
using System.ComponentModel.DataAnnotations;

namespace PayWise.Server.Dtos.Transaction;

public class UpdateTransactionDto
{
    [Required]
    public DateOnly TransactionDate { get; set; }
    
    [Required]
    public DateOnly PaymentDate { get; set; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
    public decimal Amount { get; set; }
}