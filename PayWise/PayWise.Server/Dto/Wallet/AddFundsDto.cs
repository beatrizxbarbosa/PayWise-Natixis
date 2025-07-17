using System.ComponentModel.DataAnnotations;

namespace PayWise.Server.Dtos.Wallet;
public class AddFundsDto
{
    [Required(ErrorMessage = "Required value.")]
    [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "Value must be positive.")]
    public decimal Amount { get; set; }
    [Required(ErrorMessage = "Bank Id Required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Bank Id must be a valid positive number.")]
    public int BankId { get; set; }
}
