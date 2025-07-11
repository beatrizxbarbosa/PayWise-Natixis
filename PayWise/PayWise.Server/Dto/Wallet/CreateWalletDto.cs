// Em /Dtos/Wallet/CreateWalletDto.cs
using System.ComponentModel.DataAnnotations;

namespace PayWise.Server.Dtos.Wallet;

public class CreateWalletDto
{
    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "Balance cannot be negative.")]
    public decimal Balance { get; set; } = 0; // O saldo inicial por defeito é 0

    [Required]
    public int UserId { get; set; }
}