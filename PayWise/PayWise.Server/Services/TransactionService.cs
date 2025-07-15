// Em /Services/TransactionService.cs
using PayWise.Server.Dtos.Transaction;
using PayWise.Server.Repositories;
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
        // Mapear a entidade para DTO
        return transactions.Select(t => new TransactionDto
        {
            TransactionId = t.TransactionId,
            TransactionDate = t.TransactionDate,
            PaymentDate = t.PaymentDate,
            Amount = t.Amount,
            WalletId = t.WalletId,
            TransactionType = t.TransactionType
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
            TransactionType = transaction.TransactionType
        };
    }

    // Se desejar, pode criar uma exceção customizada para maior clareza
    public class InsufficientFundsException : Exception
    {
        public InsufficientFundsException(string message) : base(message) { }
    }

    public async Task<TransactionDto?> CreateTransactionAsync(CreateTransactionDto createDto)
    {
        // Pré-requisito: Você precisa injetar o repositório da carteira no seu serviço.
        // Ex: private readonly IWalletRepository _walletRepository;

        // 1. Validar e buscar a carteira
        if (createDto.WalletId == null)
        {
            throw new ArgumentNullException(nameof(createDto.WalletId), "Wallet ID cannot be null.");
        }

        var wallet = await _walletRepository.GetByIdAsync(createDto.WalletId.Value);
        if (wallet == null)
        {
            // Retorna nulo para o controller tratar como "Não Encontrado" (404)
            return null;
        }

        // 2. Validar se a carteira tem saldo suficiente
        if (wallet.Balance < createDto.Amount)
        {
            throw new InvalidOperationException("Insufficient balance to complete the transaction.");
        }

        // --- Início da Operação ---

        // 3. Deduzir o valor do saldo da carteira
        wallet.Balance -= createDto.Amount;
        _walletRepository.Update(wallet); // Informa ao EF que a entidade Wallet foi modificada

        // 4. Registrar a nova transação
        var transaction = new Transaction
        {
            TransactionDate = createDto.TransactionDate,
            PaymentDate = createDto.PaymentDate,
            Amount = createDto.Amount,
            WalletId = createDto.WalletId,
            TransactionType = createDto.TransactionType
        };
        await _transactionRepository.AddAsync(transaction);

        // 5. Salvar ambas as alterações (atualização da Wallet e inserção da Transaction)
        await _transactionRepository.SaveChangesAsync();

        // --- Fim da Operação ---

        // 6. Mapear e retornar o DTO da transação criada
        return new TransactionDto
        {
            TransactionId = transaction.TransactionId,
            TransactionDate = transaction.TransactionDate,
            PaymentDate = transaction.PaymentDate,
            Amount = transaction.Amount,
            WalletId = transaction.WalletId,
            TransactionType = transaction.TransactionType // Incluindo o tipo no retorno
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