using PayWise.Server.Models;

namespace PayWise.Server.Repositories
{
	public interface IBankRepository
	{
		// Operação para buscar um banco pelo seu ID.
        // Retorna Task<Bank?> para indicar que pode não encontrar e ser nulo.
        Task<Bank?> GetByIdAsync(int bankId);

        // Operação para buscar todos os bancos.
        Task<IEnumerable<Bank>> GetAllAsync();

        // Operação para adicionar um novo banco.
        // Não retorna nada, apenas adiciona ao contexto.
        Task AddAsync(Bank bank);

        // Operação para marcar um banco como modificado.
        // Geralmente síncrona, pois apenas altera o estado no Change Tracker do EF.
        void Update(Bank bank);

        // Operação para marcar um banco para ser removido.
        void Delete(Bank bank);
	}
}
