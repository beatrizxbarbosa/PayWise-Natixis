// Em /Interfaces/IWalletService.cs
using PayWise.Server.Dtos.Wallet;

namespace PayWise.Server.Services;

public interface IWalletService
{
    Task<IEnumerable<WalletDto>> GetAllWalletsAsync();
    Task<WalletDto?> GetWalletByIdAsync(int id);
    Task<WalletDto> CreateWalletAsync(CreateWalletDto createDto);
    Task<bool> UpdateWalletAsync(int id, UpdateWalletDto updateDto);
    Task<bool> DeleteWalletAsync(int id);
}