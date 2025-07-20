using PayWise.Server.Dtos.Transaction;
using PayWise.Server.Interfaces;
using PayWise.Server.Models;

namespace PayWise.Server.Services;

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _transactionRepository;
    private IWalletRepository _walletRepository;

    public TransactionService(ITransactionRepository transactionRepository,
                IWalletRepository walletRepository)
    {
        _transactionRepository = transactionRepository;
        _walletRepository = walletRepository;
    }

    public async Task<IEnumerable<TransactionDto>> GetAllTransactionsAsync()
    {
        var transactions = await _transactionRepository.GetAllAsync();
        return transactions.Select(t => new TransactionDto
        {
            TransactionId = t.TransactionId,
            TransactionDate = t.TransactionDate,
            Amount = t.Amount,
            SenderWalletId = t.SenderWalletId,
            RecipientWalletId = t.RecipientWalletId,
            TransactionType = t.TransactionType
        });
    }

    public async Task<TransactionDto?> GetTransactionByIdAsync(int id)
    {
        var transaction = await _transactionRepository.GetByIdAsync(id);
        if (transaction == null) return null;

        return new TransactionDto
        {
            TransactionId = transaction.TransactionId,
            TransactionDate = transaction.TransactionDate,
            Amount = transaction.Amount,
            SenderWalletId = transaction.SenderWalletId,
            RecipientWalletId = transaction.RecipientWalletId,
            TransactionType = transaction.TransactionType
        };
    }

    public class InsufficientFundsException : Exception
    {
        public InsufficientFundsException(string message) : base(message) { }
    }

    public async Task<TransactionDto?> CreateTransactionAsync(CreateTransactionDto createDto, int userWalletId)
    {
        var senderWallet = await _walletRepository.GetByIdAsync(userWalletId);
        if (senderWallet == null)
            throw new InvalidOperationException("Sender wallet not found.");

        if (senderWallet.Balance < createDto.Amount)
            throw new InvalidOperationException("Insufficient balance.");

        Wallet? recipientWallet = null;
        if (createDto.RecipientWalletId.HasValue)
        {
            recipientWallet = await _walletRepository.GetByIdAsync(createDto.RecipientWalletId.Value);
            if (recipientWallet == null)
                throw new InvalidOperationException("Recipient wallet not found.");
        }

        senderWallet.Balance -= createDto.Amount;
        _walletRepository.Update(senderWallet);

        if (recipientWallet != null)
        {
            recipientWallet.Balance += createDto.Amount;
            _walletRepository.Update(recipientWallet);
        }

        var transaction = new Transaction
        {
            TransactionDate = DateOnly.FromDateTime(DateTime.UtcNow),
            Amount = createDto.Amount,
            SenderWalletId = senderWallet.WalletId,
            RecipientWalletId = recipientWallet?.WalletId,
            TransactionType = createDto.TransactionType
        };

        await _transactionRepository.AddAsync(transaction);
        await _transactionRepository.SaveChangesAsync();

        return new TransactionDto
        {
            TransactionId = transaction.TransactionId,
            TransactionDate = transaction.TransactionDate,
            Amount = transaction.Amount,
            SenderWalletId = transaction.SenderWalletId,
            RecipientWalletId = transaction.RecipientWalletId,
            TransactionType = transaction.TransactionType
        };
    }

    public async Task<bool> UpdateTransactionAsync(int id, UpdateTransactionDto updateDto)
    {
        var transaction = await _transactionRepository.GetByIdAsync(id);
        if (transaction == null)
            return false;

        transaction.TransactionDate = updateDto.TransactionDate;
        transaction.Amount = updateDto.Amount;
        _transactionRepository.Update(transaction);
        return await _transactionRepository.SaveChangesAsync();
    }

    public async Task<bool> DeleteTransactionAsync(int id)
    {
        var transaction = await _transactionRepository.GetByIdAsync(id);
        if (transaction == null)
            return false;
        _transactionRepository.Delete(transaction);
        return await _transactionRepository.SaveChangesAsync();
    }

    public async Task<IEnumerable<TransactionDto>> GetTransactionsByUserIdAsync(int userId)
    {
        var transactions = await _transactionRepository.GetByUserIdAsync(userId);

        return transactions.Select(t => new TransactionDto
        {
            TransactionId = t.TransactionId,
            Amount = t.Amount,
            TransactionDate = t.TransactionDate,
            SenderWalletId = t.SenderWalletId,
            RecipientWalletId = t.RecipientWalletId,
            TransactionType = t.TransactionType
        });
    }
}