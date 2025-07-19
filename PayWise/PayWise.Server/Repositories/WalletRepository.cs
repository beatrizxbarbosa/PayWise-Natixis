using Microsoft.EntityFrameworkCore;
using PayWise.Server.Interfaces;
using PayWise.Server.Models;

namespace PayWise.Server.Repositories;

public class WalletRepository : IWalletRepository
{
    private readonly PayWiseContext _context;

    public WalletRepository(PayWiseContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Wallet>> GetAllAsync()
    {
        return await _context.Wallets.Include(w => w.User).ToListAsync();
    }

    public async Task<Wallet?> GetByIdAsync(int id)
    {
        return await _context.Wallets
            .Include(w => w.User)
            .FirstOrDefaultAsync(w => w.WalletId == id);
    }

    public async Task<Wallet?> GetByUserIdAsync(int userId)
    {
        return await _context.Wallets
            .Include(w => w.User)
            .FirstOrDefaultAsync(w => w.UserId == userId);
    }

    public async Task AddAsync(Wallet wallet)
    {
        await _context.Wallets.AddAsync(wallet);
    }

    public void Update(Wallet wallet)
    {
        _context.Entry(wallet).State = EntityState.Modified;
    }

    public void Delete(Wallet wallet)
    {
        _context.Wallets.Remove(wallet);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Wallets.AnyAsync(e => e.WalletId == id);
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync() > 0;
    }
}