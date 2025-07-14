// Em /Repositories/UserBankRepository.cs
using Microsoft.EntityFrameworkCore;
using PayWise.Server.Models;
using PayWise.Server.Repositories; // Para a interface IUserBankRepository
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PayWise.Server.Repositories;

public class UserBankRepository : IUserBankRepository
{
    private readonly PayWiseContext _context;

    public UserBankRepository(PayWiseContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Bank>> GetBankAccountsByUserIdAsync(int userId)
    {
        return await _context.UserBanks
            .Where(ub => ub.UserId == userId)
            .Include(ub => ub.Bank)
            .Select(ub => ub.Bank)
            .ToListAsync();
    }

    public async Task<UserBank?> GetLinkAsync(int userId, int bankId)
    {
        return await _context.UserBanks
            .FirstOrDefaultAsync(ub => ub.UserId == userId && ub.BankId == bankId);
    }

    public async Task<UserBank?> GetMainBankAccountAsync(int userId)
    {
        return await _context.UserBanks
            .FirstOrDefaultAsync(ub => ub.UserId == userId && ub.IsMainAccount == true);
    }

    public async Task AddLinkAsync(UserBank userBank)
    {
        await _context.UserBanks.AddAsync(userBank);
    }

    public void Unlink(UserBank userBank)
    {
        _context.UserBanks.Remove(userBank);
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> ExistsUserBankAsync(int userId, int bankId)
    {
        return await _context.UserBanks
            .AnyAsync(ub => ub.UserId == userId && ub.BankId == bankId);
    }
}
