using PayWise.Server.Models;

namespace PayWise.Server.Interfaces
{
	public interface IBankRepository
	{
        Task<Bank?> GetByIdAsync(int bankId);

        Task<IEnumerable<Bank>> GetAllAsync();

        Task AddAsync(Bank bank);
        void Update(Bank bank);
        void Delete(Bank bank);
	}
}