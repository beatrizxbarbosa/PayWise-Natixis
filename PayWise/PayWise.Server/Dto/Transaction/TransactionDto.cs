using System.Text.Json.Serialization;
using PayWise.Server.Models;

namespace PayWise.Server.Dtos.Transaction;

public class TransactionDto
{
    public int TransactionId { get; set; }

    public DateOnly TransactionDate { get; set; }

    public decimal Amount { get; set; }

    public int SenderWalletId { get; set; }

    public int? RecipientWalletId { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public TransactionType TransactionType { get; set; }
}
