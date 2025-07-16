using PayWise.Server.Models;
using PayWise.Server.Dtos.Bank;

namespace PayWise.Server.Interfaces
{
    public interface IBankService
    {
        Task<Bank?> GetBankByIdAsync(int bankId);
        Task<IEnumerable<Bank>> GetAllBanksAsync();
        //O operacao de criacao recebe um DTO e retorna o model completo.
        Task<Bank> CreateBankAsync(CreateBankDto bankDto);
        //A operacao de atualizacao precisa do ID e do DTO com os novos dados.
        Task UpdateBankAsync(int bankId, UpdateBankDto bankDto);
        Task DeleteBankAsync(int bankId);
    }
}