namespace PayWise.Server.Dtos.Bank
{
    public class UpdateBankDto
    {
        //Propriedades que podem ser atualizadas
        //O Id virá da URL, nao do corpo do pedido.
        required public string BankName { get; set; }
        public string? BankLocation { get; set; }
        public string? Phone { get; set; }
    }
}
