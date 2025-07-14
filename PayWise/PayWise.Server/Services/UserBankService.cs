// Em /Services/UserBankService.cs
using PayWise.Server.Dtos.Bank;
using PayWise.Server.Dtos.UserBank;
using PayWise.Server.Interfaces;
using PayWise.Server.Models;
using PayWise.Server.Repositories;

namespace PayWise.Server.Services;

public class UserBankService : IUserBankService
{
    private readonly IUserBankRepository _userBankRepository;

    public UserBankService(IUserBankRepository userBankRepository)
    {
        _userBankRepository = userBankRepository;
    }

    public async Task<IEnumerable<BankDto>> GetUserBankAccountsAsync(int userId)
    {
        var banks = await _userBankRepository.GetBankAccountsByUserIdAsync(userId);
        return banks.Select(bank => new BankDto
        {
            BankId = bank.BankId,
            BankName = bank.BankName,
            BankLocation = bank.BankLocation,
            Phone = bank.Phone
        });
    }

    public async Task<UserBank?> LinkBankAccountAsync(int userId, CreateUserBankDto userBankDto)
    {
        var existingLink = await _userBankRepository.GetLinkAsync(userId, userBankDto.BankId);
        if (existingLink != null)
        {
            return null;
        }

        var newUserBank = new UserBank
        {
            UserId = userId,
            BankId = userBankDto.BankId,
            CreationDate = DateOnly.FromDateTime(DateTime.UtcNow),
            IsMainAccount = false
        };

        await _userBankRepository.AddLinkAsync(newUserBank);
        await _userBankRepository.SaveChangesAsync();
        return newUserBank;
    }

    public async Task<bool> SetMainBankAccountAsync(int userId, int bankId)
    {
        var newMainAccount = await _userBankRepository.GetLinkAsync(userId, bankId);
        if (newMainAccount == null) return false;

        var currentMainAccount = await _userBankRepository.GetMainBankAccountAsync(userId);
        if (currentMainAccount != null)
        {
            currentMainAccount.IsMainAccount = false;
        }

        newMainAccount.IsMainAccount = true;
        return await _userBankRepository.SaveChangesAsync();
    }

    public async Task<bool> UnlinkBankAccountAsync(int userId, int bankId)
    {
        var linkToDelete = await _userBankRepository.GetLinkAsync(userId, bankId);
        if (linkToDelete == null) return false;

        _userBankRepository.Unlink(linkToDelete);
        return await _userBankRepository.SaveChangesAsync();
    }
}