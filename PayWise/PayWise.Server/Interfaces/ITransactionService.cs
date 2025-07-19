using PayWise.Server.Dtos.Transaction;

namespace PayWise.Server.Interfaces
{
    public interface ITransactionService
    {
        Task<IEnumerable<TransactionDto>> GetAllTransactionsAsync();
        Task<TransactionDto?> GetTransactionByIdAsync(int id);
        Task<TransactionDto?> CreateTransactionAsync(CreateTransactionDto createDto);
        Task<bool> UpdateTransactionAsync(int id, UpdateTransactionDto updateDto);
        Task<bool> DeleteTransactionAsync(int id);
        Task<IEnumerable<TransactionDto>> GetTransactionsByUserIdAsync(int userId);
    }
}