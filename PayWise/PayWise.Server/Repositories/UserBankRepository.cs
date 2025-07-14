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

    public async Task<bool> ExistsUserBankAsync(int userId, int bankId)
    {
        return await _context.UserBanks.AnyAsync(ub => ub.UserId == userId && ub.BankId == bankId);
    }

    public async Task<UserBank?> GetUserBankAsync(int userId, int bankId)
    {
        return await _context.UserBanks.FirstOrDefaultAsync(ub => ub.UserId == userId && ub.BankId == bankId);
    }

    public async Task<IEnumerable<UserBank>> GetUserBanksByUserIdAsync(int userId)
    {
        return await _context.UserBanks.Where(ub => ub.UserId == userId).ToListAsync();
    }

    public async Task AddAsync(UserBank userBank)
    {
        await _context.UserBanks.AddAsync(userBank);
    }

    public void Update(UserBank userBank)
    {
        _context.UserBanks.Update(userBank);
    }

    public void Delete(UserBank userBank)
    {
        _context.UserBanks.Remove(userBank);
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync() > 0;
    }
}
