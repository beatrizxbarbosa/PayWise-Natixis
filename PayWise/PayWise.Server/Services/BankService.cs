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

		public async Task<Bank?> GetBankByIdAsync(int bankId) {
			return await _bankRepository.GetByIdAsync(bankId);
		}

		public async Task<IEnumerable<Bank>> GetAllBanksAsync() {
			return await _bankRepository.GetAllAsync();
		}

		public async Task<Bank> CreateBankAsync(CreateBankDto bankDto)
		{
			var existingBank = await _context.Banks.FirstOrDefaultAsync(b => b.BankName == bankDto.BankName);
			if (existingBank != null)
			{
				throw new Exception("This bank already exists.");
			}

			var bank = new Bank
			{
				BankName = bankDto.BankName,
				BankLocation = bankDto.BankLocation,
				Phone = bankDto.Phone
			};

			await _bankRepository.AddAsync(bank);
			await _context.SaveChangesAsync();
			return bank;
		}

		public async Task UpdateBankAsync(int bankId, UpdateBankDto bankDto)
		{
			var existingBank = await _bankRepository.GetByIdAsync(bankId);
			if (existingBank == null)
			{
				throw new KeyNotFoundException("Bank not found.");
			}

			existingBank.BankName = bankDto.BankName;
			existingBank.BankLocation = bankDto.BankLocation;
			existingBank.Phone = bankDto.Phone;

			_bankRepository.Update(existingBank);
			await _context.SaveChangesAsync();
		}

		public async Task DeleteBankAsync(int bankId)
		{
			var bankToDelete = await _bankRepository.GetByIdAsync(bankId);
			if (bankToDelete != null)
			{
				_bankRepository.Delete(bankToDelete);
				await _context.SaveChangesAsync();
			}
		}
	}
}