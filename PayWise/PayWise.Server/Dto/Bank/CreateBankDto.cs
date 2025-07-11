namespace PayWise.Server.Dtos.Bank
{
    public class CreateBankDto
    {
        required public string BankName { get; set; }
        public string? BankLocation { get; set; }
        public string? Phone { get; set; }
    }

}

