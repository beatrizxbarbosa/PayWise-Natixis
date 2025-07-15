// Em /Interfaces/IUserBankService.cs
using PayWise.Server.Dtos.Bank;
using PayWise.Server.Dtos.UserBank;
using PayWise.Server.Models;

namespace PayWise.Server.Interfaces
{
    public interface IUserBankService
    {
        Task<IEnumerable<BankDto>> GetUserBankAccountsAsync(int userId);
        Task<UserBank?> LinkBankAccountAsync(int userId, CreateUserBankDto userBankDto);
        Task<bool> SetMainBankAccountAsync(int userId, int bankId);
        Task<bool> UnlinkBankAccountAsync(int userId, int bankId);
    }
}