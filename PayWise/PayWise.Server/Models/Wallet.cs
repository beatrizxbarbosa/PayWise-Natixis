namespace PayWise.Server.Models;

public partial class Wallet
{
    public int WalletId { get; set; }

    public decimal Balance { get; set; }

    public int? UserId { get; set; }

    public virtual ICollection<Transaction> SentTransactions { get; set; } = new List<Transaction>();
    public virtual ICollection<Transaction> ReceivedTransactions { get; set; } = new List<Transaction>();

    public virtual User? User { get; set; }
}
