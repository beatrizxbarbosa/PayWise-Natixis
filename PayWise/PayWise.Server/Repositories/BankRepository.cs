using PayWise.Server.Models;
using PayWise.Server.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace PayWise.Server.Repositories
{
    public class BankRepository : IBankRepository
    {
        //O repositorio depende do DBContext para funcionar.
        private readonly PayWiseContext _context;
        //O dbcontext é injetado a partir do construtor
        public BankRepository(PayWiseContext context)
        {
            _context = context;
        }

        // Usa o método FindAsync do EF, que é otimizado para buscar por chave primária.
        public async Task<Bank?> GetByIdAsync(int bankId)
        {
            return await _context.Banks.FindAsync(bankId);
        }

        // Usa ToListAsync para buscar todos os registos da tabela Banks.
        public async Task<IEnumerable<Bank>> GetAllAsync()
        {
            return await _context.Banks.ToListAsync();
        }

        // Adiciona a nova entidade ao Change Tracker do EF.
        // A base de dados ainda não foi alterada.
        public async Task AddAsync(Bank bank)
        {
            await _context.Banks.AddAsync(bank);
        }

        // Apenas informa ao Change Tracker que esta entidade foi modificada.
        public void Update(Bank bank)
        {
            _context.Banks.Update(bank);
        }

        // Informa ao Change Tracker que esta entidade deve ser removida.
        public void Delete(Bank bank)
        {
            _context.Banks.Remove(bank);
        }
    }
}
