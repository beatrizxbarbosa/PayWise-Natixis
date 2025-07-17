using PayWise.Server.Models;
using PayWise.Server.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace PayWise.Server.Repositories
{
    public class BankRepository : IBankRepository
    {
        private readonly PayWiseContext _context;
    
        public BankRepository(PayWiseContext context)
        {
            _context = context;
        }

        public async Task<Bank?> GetByIdAsync(int bankId)
        {
            return await _context.Banks.FindAsync(bankId);
        }

        public async Task<IEnumerable<Bank>> GetAllAsync()
        {
            return await _context.Banks.ToListAsync();
        }

        public async Task AddAsync(Bank bank)
        {
            await _context.Banks.AddAsync(bank);
        }

        public void Update(Bank bank)
        {
            _context.Banks.Update(bank);
        }

        public void Delete(Bank bank)
        {
            _context.Banks.Remove(bank);
        }
    }
}
