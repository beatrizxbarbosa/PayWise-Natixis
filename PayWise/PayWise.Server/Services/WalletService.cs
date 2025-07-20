using PayWise.Server.Dtos.Wallet;
using PayWise.Server.Interfaces;
using PayWise.Server.Models;
using System.Security.Claims;

namespace PayWise.Server.Services;

public class WalletService : IWalletService
{
    private readonly IWalletRepository _walletRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IUserBankRepository _userBankRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public WalletService(IWalletRepository walletRepository,
                         ITransactionRepository transactionRepository,
                         IUserBankRepository userBankRepository,
                         IHttpContextAccessor httpContextAccessor)
    {
        _walletRepository = walletRepository;
        _transactionRepository = transactionRepository;
        _userBankRepository = userBankRepository;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<IEnumerable<WalletDto>> GetAllWalletsAsync()
    {
        var wallets = await _walletRepository.GetAllAsync();
        return wallets.Select(w => new WalletDto
        {
            WalletId = w.WalletId,
            Balance = w.Balance,
            UserId = w.UserId,
            UserName = w.User?.UserName
        });
    }

    public async Task<WalletDto?> GetWalletByIdAsync(int id)
    {
        var wallet = await _walletRepository.GetByIdAsync(id);
        if (wallet == null)
            return null;

        var user = _httpContextAccessor.HttpContext?.User;
        var userIdClaim = user?.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userIdClaim == null)
            return null;

        var currentUserId = int.Parse(userIdClaim);
        if (wallet.UserId == currentUserId || user.IsInRole("Admin"))
        {
            return new WalletDto
            {
                WalletId = wallet.WalletId,
                Balance = wallet.Balance,
                UserId = wallet.UserId,
                UserName = wallet.User?.UserName
            };
        }
        return null;
    }

    public async Task<WalletDto> CreateWalletAsync(CreateWalletDto createDto)
    {
        var wallet = new Wallet
        {
            Balance = createDto.Balance,
            UserId = createDto.UserId
        };

        await _walletRepository.AddAsync(wallet);
        await _walletRepository.SaveChangesAsync();

        return new WalletDto
        {
            WalletId = wallet.WalletId,
            Balance = wallet.Balance,
            UserId = wallet.UserId,
        };
    }

    public async Task<bool> UpdateWalletAsync(int id, UpdateWalletDto updateDto)
    {
        var existingWallet = await _walletRepository.GetByIdAsync(id);
        if (existingWallet == null)
        {
            return false;
        }
        existingWallet.Balance = updateDto.Balance;
        _walletRepository.Update(existingWallet);
        return await _walletRepository.SaveChangesAsync();
    }

    public async Task<bool> DeleteWalletAsync(int id)
    {
        var walletToDelete = await _walletRepository.GetByIdAsync(id);

        if (walletToDelete == null)
            return false;

        var hasTransactions = await _transactionRepository.HasTransactionsForWalletAsync(id);

        if (hasTransactions)
        {
            throw new InvalidOperationException("Not possible to delete a wallet with existent transactions.");
        }
        _walletRepository.Delete(walletToDelete);
        return await _walletRepository.SaveChangesAsync();
    }

    public async Task<WalletDto?> GetWallet(int userId)
    {
        var wallets = await _walletRepository.GetAllAsync();
        var wallet = wallets.FirstOrDefault(w => w.UserId == userId);

        if (wallet == null)
        {
            return null;
        }
        return new WalletDto
        {
            WalletId = wallet.WalletId,
            Balance = wallet.Balance,
            UserId = wallet.UserId,
            UserName = wallet.User?.UserName
        };
    }

    public async Task<WalletDto> AddFundsToWallet(int userId, AddFundsDto fundsDto)
    {
        if (fundsDto.Amount <= 0)
        {
            throw new ArgumentException("Deposit value must be positive.", nameof(fundsDto.Amount));
        }

        var systemWallet = await _walletRepository.GetByIdAsync(-1);
        var userWallet = await _walletRepository.GetByUserIdAsync(userId);

        if (userWallet == null)
        {
            throw new InvalidOperationException($"Wallet not found for User Id: {userId}.");
        }

        var userBankExists = await _userBankRepository.ExistsUserBankAsync(userId, fundsDto.BankId);

        if (!userBankExists)
        {
            throw new ArgumentException($"Account with ID {fundsDto.BankId} is not linked to the user ID: ", nameof(fundsDto.BankId));
        }

        userWallet.Balance += fundsDto.Amount;
        _walletRepository.Update(userWallet);

        var transaction = new Transaction
        {
            TransactionDate = DateOnly.FromDateTime(DateTime.Now.Date),
            Amount = fundsDto.Amount,
            TransactionType = TransactionType.Deposit,
            SenderWalletId = -1,
            SenderWallet = systemWallet,
            RecipientWallet = userWallet,
            RecipientWalletId = userWallet.WalletId,
        };

        await _transactionRepository.AddAsync(transaction);
        await _transactionRepository.SaveChangesAsync();
        return new WalletDto { WalletId = userWallet.WalletId, Balance = userWallet.Balance, UserId = userWallet.UserId };
    }


    public async Task<WalletDto> WithdrawFundsFromWallet(int userId, WithdrawDto withdrawDto)
    {
        if (withdrawDto.Amount <= 0)
        {
            throw new ArgumentException("Withdraw value must be a positive number", nameof(withdrawDto.Amount));
        }

        var wallets = await _walletRepository.GetAllAsync();
        var wallet = wallets.FirstOrDefault(w => w.UserId == userId);

        if (wallet == null)
        {
            throw new InvalidOperationException($"Wallet not found for user Id: {userId}.");
        }

        if (wallet.Balance < withdrawDto.Amount)
        {
            throw new ArgumentException("Insuficient funds on wallet to do the transaction.");
        }

        var userBankExists = await _userBankRepository.ExistsUserBankAsync(userId, withdrawDto.BankId);

        if (!userBankExists)
        {
            throw new ArgumentException($"BankAccount id: {withdrawDto.BankId} is not linked to this user or is not a valid Bank Account ", nameof(withdrawDto.BankId));
        }

        wallet.Balance -= withdrawDto.Amount;
        _walletRepository.Update(wallet);

        var transaction = new Transaction
        {
            TransactionDate = DateOnly.FromDateTime(DateTime.Now.Date),
            Amount = withdrawDto.Amount,
            TransactionType = TransactionType.Withdrawal,
            SenderWalletId = wallet.WalletId,
            SenderWallet = wallet,
            RecipientWalletId = null,
            RecipientWallet = null
        };

        await _transactionRepository.AddAsync(transaction);
        await _transactionRepository.SaveChangesAsync();
        return new WalletDto { WalletId = wallet.WalletId, Balance = wallet.Balance, UserId = wallet.UserId };
    }
}