using PayWise.Server.Models;

namespace PayWise.Server.Interfaces
{
    public interface IWalletRepository
    {
        Task<IEnumerable<Wallet>> GetAllAsync();
        Task<Wallet?> GetByIdAsync(int id);
        Task<Wallet?> GetByUserIdAsync(int userId);
        Task AddAsync(Wallet wallet);
        void Update(Wallet wallet);
        void Delete(Wallet wallet);
        Task<bool> ExistsAsync(int id);
        Task<bool> SaveChangesAsync();
    }
}