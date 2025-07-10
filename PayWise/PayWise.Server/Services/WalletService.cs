// Em /Services/WalletService.cs
using PayWise.Server.Dtos.Wallet;
using PayWise.Server.Repositories;
using PayWise.Server.Models;

namespace PayWise.Server.Services;

public class WalletService : IWalletService
{
    private readonly IWalletRepository _walletRepository;

    public WalletService(IWalletRepository walletRepository)
    {
        _walletRepository = walletRepository;
    }

    public async Task<IEnumerable<WalletDto>> GetAllWalletsAsync()
    {
        var wallets = await _walletRepository.GetAllAsync();
        // Mapear a lista de Entidades para uma lista de DTOs
        return wallets.Select(w => new WalletDto
        {
            WalletId = w.WalletId,
            Balance = w.Balance,
            UserId = w.UserId,
            UserName = w.User?.UserName // O '?' evita erro se o User for nulo
        });
    }

    public async Task<WalletDto?> GetWalletByIdAsync(int id)
    {
        var wallet = await _walletRepository.GetByIdAsync(id);
        if (wallet == null)
        {
            return null;
        }

        // Mapear a Entidade para um DTO
        return new WalletDto
        {
            WalletId = wallet.WalletId,
            Balance = wallet.Balance,
            UserId = wallet.UserId,
            UserName = wallet.User?.UserName
        };
    }

    public async Task<WalletDto> CreateWalletAsync(CreateWalletDto createDto)
    {
        // Mapear o DTO para a Entidade
        var wallet = new Wallet
        {
            Balance = createDto.Balance,
            UserId = createDto.UserId
        };

        await _walletRepository.AddAsync(wallet);
        await _walletRepository.SaveChangesAsync();

        // Mapear a nova entidade (com ID) de volta para um DTO para retornar ao cliente
        return new WalletDto
        {
            WalletId = wallet.WalletId,
            Balance = wallet.Balance,
            UserId = wallet.UserId,
            // O User não será carregado aqui, a menos que seja recarregado do banco.
            // Para este caso, retornar o UserName pode ser omitido ou requer uma segunda busca.
        };
    }

    public async Task<bool> UpdateWalletAsync(int id, UpdateWalletDto updateDto)
    {
        var existingWallet = await _walletRepository.GetByIdAsync(id);
        if (existingWallet == null)
        {
            return false; // Retorna false se a carteira não for encontrada
        }

        // Lógica de negócio: atualiza o saldo
        existingWallet.Balance = updateDto.Balance;

        _walletRepository.Update(existingWallet);
        return await _walletRepository.SaveChangesAsync(); // Retorna true se a alteração foi salva
    }

    public async Task<bool> DeleteWalletAsync(int id)
    {
        var walletToDelete = await _walletRepository.GetByIdAsync(id);
        if (walletToDelete == null)
        {
            return false;
        }

        _walletRepository.Delete(walletToDelete);
        return await _walletRepository.SaveChangesAsync();
    }
}