// Em /Dtos/Wallet/WalletDto.cs
namespace PayWise.Server.Dtos.Wallet;

public class WalletDto
{
    public int WalletId { get; set; }
    public decimal Balance { get; set; }
    public int? UserId { get; set; }
    public string? UserName { get; set; } // Útil para mostrar o nome do dono da carteira no frontend
}