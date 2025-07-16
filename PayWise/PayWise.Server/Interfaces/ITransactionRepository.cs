// Em /Interfaces/ITransactionRepository.cs
using PayWise.Server.Models;

namespace PayWise.Server.Interfaces
{
    public interface ITransactionRepository
    {
        Task<IEnumerable<Transaction>> GetAllAsync();
        Task<Transaction?> GetByIdAsync(int id);
        Task<Transaction> AddAsync(Transaction transaction);
        void Update(Transaction transaction); // A atualização no EF é síncrona
        void Delete(Transaction transaction); // A remoção no EF é síncrona
        Task<bool> SaveChangesAsync();
        Task<bool> HasTransactionsForWalletAsync(int walletId);
    }
}

