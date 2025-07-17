using PayWise.Server.Models;
using PayWise.Server.Dtos.Bank;

namespace PayWise.Server.Interfaces
{
    public interface IBankService
    {
        Task<Bank?> GetBankByIdAsync(int bankId);
        Task<IEnumerable<Bank>> GetAllBanksAsync();
        Task<Bank> CreateBankAsync(CreateBankDto bankDto);
        Task UpdateBankAsync(int bankId, UpdateBankDto bankDto);
        Task DeleteBankAsync(int bankId);
    }
}