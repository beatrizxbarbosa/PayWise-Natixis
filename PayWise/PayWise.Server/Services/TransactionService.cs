// Em /Services/TransactionService.cs
using PayWise.Server.Dtos.Transaction;
using PayWise.Server.Repositories;
using PayWise.Server.Models;

namespace PayWise.Server.Services;

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _transactionRepository;

    public TransactionService(ITransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public async Task<IEnumerable<TransactionDto>> GetAllTransactionsAsync()
    {
        var transactions = await _transactionRepository.GetAllAsync();
        // Mapear a entidade para DTO
        return transactions.Select(t => new TransactionDto
        {
            TransactionId = t.TransactionId,
            TransactionDate = t.TransactionDate,
            PaymentDate = t.PaymentDate,
            Amount = t.Amount,
            WalletId = t.WalletId,
            TransactionTypeName = t.TransactionType?.TransactionType1 // Usar o ?. para evitar null reference
        });
    }

    public async Task<TransactionDto?> GetTransactionByIdAsync(int id)
    {
        var transaction = await _transactionRepository.GetByIdAsync(id);
        if (transaction == null) return null;

        // Mapear a entidade para DTO
        return new TransactionDto
        {
            TransactionId = transaction.TransactionId,
            TransactionDate = transaction.TransactionDate,
            PaymentDate = transaction.PaymentDate,
            Amount = transaction.Amount,
            WalletId = transaction.WalletId,
            TransactionTypeName = transaction.TransactionType?.TransactionType1
        };
    }

    public async Task<TransactionDto> CreateTransactionAsync(CreateTransactionDto createDto)
    {
        // Mapear o DTO para a entidade
        var transaction = new Transaction
        {
            TransactionDate = createDto.TransactionDate,
            PaymentDate = createDto.PaymentDate,
            Amount = createDto.Amount,
            WalletId = createDto.WalletId,
            TransactionTypeId = createDto.TransactionTypeId
        };

        await _transactionRepository.AddAsync(transaction);
        await _transactionRepository.SaveChangesAsync();

        // Mapear a entidade criada de volta para um DTO para retornar ao cliente
        // Você precisaria recarregar a entidade para obter o tipo, ou fazer o mapeamento manualmente
        return new TransactionDto 
        {
             TransactionId = transaction.TransactionId,
             TransactionDate = transaction.TransactionDate,
             PaymentDate = transaction.PaymentDate,
             Amount = transaction.Amount,
             WalletId = transaction.WalletId
        };
    }

    public async Task<bool> UpdateTransactionAsync(int id, UpdateTransactionDto updateDto)
    {
        var transaction = await _transactionRepository.GetByIdAsync(id);
        if (transaction == null) return false;

        // Atualizar propriedades da entidade com os dados do DTO
        transaction.TransactionDate = updateDto.TransactionDate;
        transaction.PaymentDate = updateDto.PaymentDate;
        transaction.Amount = updateDto.Amount;

        _transactionRepository.Update(transaction);
        return await _transactionRepository.SaveChangesAsync();
    }

    public async Task<bool> DeleteTransactionAsync(int id)
    {
        var transaction = await _transactionRepository.GetByIdAsync(id);
        if (transaction == null) return false;

        _transactionRepository.Delete(transaction);
        return await _transactionRepository.SaveChangesAsync();
    }
}