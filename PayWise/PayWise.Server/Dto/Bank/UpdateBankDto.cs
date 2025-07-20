namespace PayWise.Server.Dtos.Bank
{
    public class UpdateBankDto
    {
        required public string BankName { get; set; }
        public string? BankLocation { get; set; }
        public string? Phone { get; set; }
    }
}
