namespace PayWise.Server.Dtos.UserBank;
public class UserBankDetailsDto
{
    public int BankId { get; set; }
    public string BankName { get; set; } = null!;
    public bool IsMainAccount { get; set; }
}