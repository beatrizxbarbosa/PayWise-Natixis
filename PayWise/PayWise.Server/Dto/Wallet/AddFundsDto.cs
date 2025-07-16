using System.ComponentModel.DataAnnotations;

namespace PayWise.Server.Dtos.Wallet;

/// DTO para receber dados ao adicionar fundos à carteira.
public class AddFundsDto
{
    [Required(ErrorMessage = "O valor é obrigatório.")]
    [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "O valor deve ser positivo.")]
    public decimal Amount { get; set; } // O valor a ser adicionado

    [Required(ErrorMessage = "O ID do banco é obrigatório.")]
    [Range(1, int.MaxValue, ErrorMessage = "O ID do banco deve ser um número positivo válido.")]
    public int BankId { get; set; }     // O ID do banco de onde os fundos virão
}
