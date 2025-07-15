using PayWise.Server.Models;
using PayWise.Server.Dtos.Bank;
using PayWise.Server.Repositories;
using PayWise.Server.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace PayWise.Server.Services
{
	public class BankService : IBankService
	{
		private readonly IBankRepository _bankRepository;
		private readonly PayWiseContext _context;
		//Construtor, injetamos context e bank repo
		public BankService(IBankRepository bankRepository,
			PayWiseContext context)
		{
			_bankRepository = bankRepository;
			_context = context;
		}

		//repassa a chamada para o repositorio
		public async Task<Bank?> GetBankByIdAsync(int bankId)
		{
			return await _bankRepository.GetByIdAsync(bankId);
		}

		public async Task<IEnumerable<Bank>> GetAllBanksAsync()
		{
			return await _bankRepository.GetAllAsync();
		}

		public async Task<Bank> CreateBankAsync(CreateBankDto bankDto)
		{
			// Lógica de Negócio (exemplo): verificar se já existe um banco com o mesmo nome.
			var existingBank = await _context.Banks.FirstOrDefaultAsync(b => b.BankName == bankDto.BankName);
			if (existingBank != null)
			{
				throw new Exception("Banco com este nome já existe.");
			}

			// Mapeia do DTO para o Model
			var bank = new Bank
			{
				BankName = bankDto.BankName,
				BankLocation = bankDto.BankLocation,
				Phone = bankDto.Phone
			};

			await _bankRepository.AddAsync(bank);
			await _context.SaveChangesAsync(); // O Service é responsável por salvar!

			return bank; // Retorna a entidade completa com o novo ID.
		}

		public async Task UpdateBankAsync(int bankId, UpdateBankDto bankDto)
		{
			var existingBank = await _bankRepository.GetByIdAsync(bankId);
			if (existingBank == null)
			{
				throw new KeyNotFoundException("Banco não encontrado.");
			}

			// Atualiza as propriedades da entidade existente com os dados do DTO
			existingBank.BankName = bankDto.BankName;
			existingBank.BankLocation = bankDto.BankLocation;
			existingBank.Phone = bankDto.Phone;

			_bankRepository.Update(existingBank);
			await _context.SaveChangesAsync(); // Salva as alterações na base de dados.
		}

		public async Task DeleteBankAsync(int bankId)
		{
			var bankToDelete = await _bankRepository.GetByIdAsync(bankId);
			if (bankToDelete != null)
			{
				_bankRepository.Delete(bankToDelete);
				await _context.SaveChangesAsync(); // Salva a remoção.
			}
		}
	}
}


