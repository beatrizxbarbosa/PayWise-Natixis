using System.Text.Json.Serialization;
using PayWise.Server.Models;

namespace PayWise.Server.Dtos.Transaction;

public class TransactionDto
{
    public int TransactionId { get; set; }
    public DateOnly TransactionDate { get; set; }
    public DateOnly PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public int? WalletId { get; set; }
    
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public TransactionType TransactionType { get; set; }
}