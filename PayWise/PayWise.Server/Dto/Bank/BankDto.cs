// Em /Dtos/Bank/BankDto.cs
namespace PayWise.Server.Dtos.Bank;

public class BankDto
{
    public int BankId { get; set; }
    public string? BankName { get; set; }
    public string? BankLocation { get; set; }
    public string? Phone { get; set; }
}