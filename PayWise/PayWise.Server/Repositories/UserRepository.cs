using Microsoft.EntityFrameworkCore;
using PayWise.Server.Interfaces;
using PayWise.Server.Models;

public class UserRepository : IUserRepository
{
    private readonly PayWiseContext _context;

    public UserRepository(PayWiseContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }

    public void Update(User user)
    {
        _context.Users.Update(user);
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync() > 0;
    }
}
