// Em /Dtos/UserBank/CreateUserBankDto.cs
using System.ComponentModel.DataAnnotations;

namespace PayWise.Server.Dtos.UserBank;

public class CreateUserBankDto
{
    [Required]
    public int BankId { get; set; }
}