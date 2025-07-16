// Em /Repositories/TransactionRepository.cs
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
        // Usar Include para carregar os dados relacionados
        return await _context.Transactions
                             .ToListAsync();
    }

    public async Task<Transaction?> GetByIdAsync(int id)
    {
        // Usar Include para carregar os dados relacionados
        return await _context.Transactions
                             //.Include(t => t.TransactionType)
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
}