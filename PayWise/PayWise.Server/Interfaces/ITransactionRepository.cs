using PayWise.Server.Models;

namespace PayWise.Server.Interfaces
{
    public interface ITransactionRepository
    {
        Task<IEnumerable<Transaction>> GetAllAsync();
        Task<Transaction?> GetByIdAsync(int id);
        Task<Transaction> AddAsync(Transaction transaction);
        void Update(Transaction transaction);
        void Delete(Transaction transaction);
        Task<bool> SaveChangesAsync();
        Task<bool> HasTransactionsForWalletAsync(int walletId);
        Task<IEnumerable<Transaction>> GetBySenderUserIdAsync(int userId);

        Task<IEnumerable<Transaction>> GetByRecipientUserIdAsync(int userId);

        Task<IEnumerable<Transaction>> GetByUserIdAsync(int userId);
    }
}

