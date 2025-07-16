// Em /Interfaces/IUserBankRepository.cs
using PayWise.Server.Models;
using System.Threading.Tasks;

namespace PayWise.Server.Interfaces
{
    public interface IUserBankRepository
    {
        Task<IEnumerable<Bank>> GetBankAccountsByUserIdAsync(int userId);
        Task<UserBank?> GetLinkAsync(int userId, int bankId);
        Task<UserBank?> GetMainBankAccountAsync(int userId);
        Task AddLinkAsync(UserBank userBank);
        void Unlink(UserBank userBank);
        Task<bool> SaveChangesAsync();
        Task<bool> ExistsUserBankAsync(int userId, int bankId);
    }
}