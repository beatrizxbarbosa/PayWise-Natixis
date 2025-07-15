// Em /Interfaces/IWalletService.cs
using PayWise.Server.Dtos.Wallet;

namespace PayWise.Server.Interfaces
{
    public interface IWalletService
    {
        Task<IEnumerable<WalletDto>> GetAllWalletsAsync();
        Task<WalletDto?> GetWalletByIdAsync(int id);
        Task<WalletDto> CreateWalletAsync(CreateWalletDto createDto);
        Task<bool> UpdateWalletAsync(int id, UpdateWalletDto updateDto);
        Task<bool> DeleteWalletAsync(int id);
        Task<WalletDto?> GetWallet(int userId);
        Task<WalletDto> AddFundsToWallet(int userId, AddFundsDto fundsDto);
        Task<WalletDto> WithdrawFundsFromWallet(int userId, WithdrawDto withdrawDto);
    }
}