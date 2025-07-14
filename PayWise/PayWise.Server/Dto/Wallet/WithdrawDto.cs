using System.ComponentModel.DataAnnotations;

namespace PayWise.Server.Dtos.Wallet;

/// DTO para receber dados ao sacar fundos da carteira.
public class WithdrawDto
{
    [Required(ErrorMessage = "O valor é obrigatório.")]
    [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "O valor deve ser positivo.")]
    public decimal Amount { get; set; } // O valor a ser sacado

    [Required(ErrorMessage = "O ID do banco é obrigatório.")]
    [Range(1, int.MaxValue, ErrorMessage = "O ID do banco deve ser um número positivo válido.")]
    public int BankId { get; set; }     // O ID do banco para onde os fundos irão
}
