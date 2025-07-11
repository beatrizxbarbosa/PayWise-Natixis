// Em /Dtos/Wallet/UpdateWalletDto.cs
using System.ComponentModel.DataAnnotations;

namespace PayWise.Server.Dtos.Wallet;

public class UpdateWalletDto
{
    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "Balance cannot be negative.")]
    public decimal Balance { get; set; }
}