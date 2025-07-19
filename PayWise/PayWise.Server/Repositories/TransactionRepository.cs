using Microsoft.EntityFrameworkCore;
using PayWise.Server.Models;
using PayWise.Server.Interfaces;

namespace PayWise.Server.Repositories;
public class TransactionRepository : ITransactionRepository
{
    private readonly PayWiseContext _context;

    public TransactionRepository(PayWiseContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Transaction>> GetAllAsync()
    {
        return await _context.Transactions.ToListAsync();
    }

    public async Task<Transaction?> GetByIdAsync(int id)
    {
        return await _context.Transactions
                             .FirstOrDefaultAsync(t => t.TransactionId == id);
    }

    public async Task<Transaction> AddAsync(Transaction transaction)
    {
        await _context.Transactions.AddAsync(transaction);
        return transaction;
    }

    public void Update(Transaction transaction)
    {
        _context.Entry(transaction).State = EntityState.Modified;
    }

    public void Delete(Transaction transaction)
    {
        _context.Transactions.Remove(transaction);
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> HasTransactionsForWalletAsync(int walletId)
    {
        return await _context.Transactions.AnyAsync(t => t.WalletId == walletId);
    }
    
    public async Task<IEnumerable<Transaction>> GetByUserIdAsync(int userId)
        {
            return await _context.Transactions
                .Where(t => t.Wallet != null && t.Wallet.User != null && t.Wallet.User.UserId == userId)
                .ToListAsync();
        }
}