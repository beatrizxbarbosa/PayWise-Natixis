// Em /Services/WalletService.cs
using PayWise.Server.Dtos.Wallet;
using PayWise.Server.Repositories;
using PayWise.Server.Models;


namespace PayWise.Server.Services;

public class WalletService : IWalletService
{
    private readonly IWalletRepository _walletRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IUserBankRepository _userBankRepository;

    public WalletService(IWalletRepository walletRepository,
                         ITransactionRepository transactionRepository,
                         IUserBankRepository userBankRepository)
    {
        _walletRepository = walletRepository;
        _transactionRepository = transactionRepository;
        _userBankRepository = userBankRepository;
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

    /// Recupera os detalhes da carteira (incluindo o saldo atual) para o usuário autenticado.
    /// Um usuário tipicamente possui uma carteira principal neste modelo.
    
    /// <param name="userId">O ID do usuário autenticado.</param>
    /// <returns>Um WalletDto contendo as informações da carteira, ou null se não encontrada.</returns>
    
    /// Recupera os detalhes da carteira (incluindo o saldo atual) para o usuário autenticado.
    /// Um usuário tipicamente possui uma carteira principal neste modelo.
    
    /// <param name="userId">O ID do usuário autenticado.</param>
    /// <returns>Um WalletDto contendo as informações da carteira, ou null se não encontrada.</returns>
    public async Task<WalletDto?> GetWallet(int userId)
    {
        // Busca a carteira associada ao usuário.
        // Assumimos que GetAllAsync retorna IQueryable ou que você pode filtrar após
        // Se o seu WalletRepository tem um método para buscar por UserId, use-o para melhor performance.
        var wallets = await _walletRepository.GetAllAsync();
        var wallet = wallets.FirstOrDefault(w => w.UserId == userId);

        if (wallet == null)
        {
            return null;
        }

        // Mapeia para um DTO para retornar apenas o necessário
        return new WalletDto
        {
            WalletId = wallet.WalletId,
            Balance = wallet.Balance,
            UserId = wallet.UserId,
            UserName = wallet.User?.UserName // Acessa o nome do usuário se carregado
        };
    }

    /// Gerencia o processo de transferência de dinheiro de uma conta bancária vinculada para a carteira.
    /// Este método cria uma nova transação do tipo "depósito".
    
    /// <param name="userId">O ID do usuário autenticado que está adicionando fundos.</param>
    /// <param name="fundsDto">DTO contendo o valor e o ID do banco para o depósito.</param>
    /// <returns>O WalletDto atualizado com o novo saldo.</returns>
    /// <exception cref="ArgumentException">Lançada se a entrada for inválida ou a conta bancária não estiver vinculada.</exception>
    /// <exception cref="InvalidOperationException">Lançada se a carteira do usuário não for encontrada.</exception>
    public async Task<WalletDto> AddFundsToWallet(int userId, AddFundsDto fundsDto)
    {
        // 1. Validação de entrada
        if (fundsDto.Amount <= 0)
        {
            throw new ArgumentException("O valor do depósito deve ser um número positivo.", nameof(fundsDto.Amount));
        }

        // 2. Encontrar a carteira do usuário
        var wallets = await _walletRepository.GetAllAsync();
        var wallet = wallets.FirstOrDefault(w => w.UserId == userId);

        if (wallet == null)
        {
            throw new InvalidOperationException($"Carteira não encontrada para o usuário com ID {userId}.");
        }

        // 3. Verificar se a conta bancária está vinculada ao usuário usando o novo repositório
        var userBankExists = await _userBankRepository.ExistsUserBankAsync(userId, fundsDto.BankId);

        if (!userBankExists)
        {
            throw new ArgumentException($"A conta bancária com ID {fundsDto.BankId} não está vinculada a este usuário.", nameof(fundsDto.BankId));
        }

        // 4. Atualizar o saldo da carteira
        wallet.Balance += fundsDto.Amount;
        _walletRepository.Update(wallet); // Marca a carteira para ser atualizada

        // 5. Criar uma nova transação de depósito
        var transaction = new Transaction
        {
            TransactionDate = DateOnly.FromDateTime(DateTime.Now.Date), // CORREÇÃO: Converte para DateOnly
            PaymentDate = DateOnly.FromDateTime(DateTime.Now.Date),     // CORREÇÃO: Converte para DateOnly
            Amount = fundsDto.Amount,
            TransactionType = TransactionType.Deposit, // Usa o enum diretamente
            WalletId = wallet.WalletId
        };

        await _transactionRepository.AddAsync(transaction); // Adiciona a nova transação ao contexto

        // 6. Salvar as alterações no banco de dados (atualiza o saldo da carteira e insere a transação)
        // O SaveChangesAsync do TransactionRepository salvará todas as alterações do contexto.
        await _transactionRepository.SaveChangesAsync();

        // 7. Retornar o DTO da carteira atualizado
        return new WalletDto { WalletId = wallet.WalletId, Balance = wallet.Balance, UserId = wallet.UserId };
    }

    
    /// Lida com a transferência de dinheiro da carteira de volta para a conta bancária principal vinculada do usuário.
    /// Isso cria uma transação do tipo "saque".
    
    /// <param name="userId">O ID do usuário autenticado que está sacando fundos.</param>
    /// <param name="withdrawDto">DTO contendo o valor e o ID do banco para o saque.</param>
    /// <returns>O WalletDto atualizado com o novo saldo.</returns>
    /// <exception cref="ArgumentException">Lançada se a entrada for inválida, saldo insuficiente, ou conta bancária não vinculada/principal.</exception>
    /// <exception cref="InvalidOperationException">Lançada se a carteira do usuário não for encontrada.</exception>
    public async Task<WalletDto> WithdrawFundsFromWallet(int userId, WithdrawDto withdrawDto)
    {
        // 1. Validação de entrada
        if (withdrawDto.Amount <= 0)
        {
            throw new ArgumentException("O valor do saque deve ser um número positivo.", nameof(withdrawDto.Amount));
        }

        // 2. Encontrar a carteira do usuário
        var wallets = await _walletRepository.GetAllAsync();
        var wallet = wallets.FirstOrDefault(w => w.UserId == userId);

        if (wallet == null)
        {
            throw new InvalidOperationException($"Carteira não encontrada para o usuário com ID {userId}.");
        }

        // 3. Verificar saldo suficiente
        if (wallet.Balance < withdrawDto.Amount)
        {
            throw new ArgumentException("Saldo insuficiente na carteira para realizar o saque.");
        }

        // 4. Verificar se a conta bancária está vinculada ao usuário usando o novo repositório
        var userBankExists = await _userBankRepository.ExistsUserBankAsync(userId, withdrawDto.BankId);

        if (!userBankExists)
        {
            throw new ArgumentException($"A conta bancária com ID {withdrawDto.BankId} não está vinculada a este usuário ou não é uma conta válida para saque.", nameof(withdrawDto.BankId));
        }

        // 5. Atualizar o saldo da carteira
        wallet.Balance -= withdrawDto.Amount;
        _walletRepository.Update(wallet); // Marca a carteira para ser atualizada

        // 6. Criar uma nova transação de saque
        var transaction = new Transaction
        {
            TransactionDate = DateOnly.FromDateTime(DateTime.Now.Date), // CORREÇÃO: Converte para DateOnly
            PaymentDate = DateOnly.FromDateTime(DateTime.Now.Date),     // CORREÇÃO: Converte para DateOnly
            Amount = withdrawDto.Amount,
            TransactionType = TransactionType.Withdrawal, // Usa o enum diretamente
            WalletId = wallet.WalletId
        };

        await _transactionRepository.AddAsync(transaction); // Adiciona a nova transação ao contexto

        // 7. Salvar as alterações no banco de dados (atualiza o saldo da carteira e insere a transação)
        // O SaveChangesAsync do TransactionRepository salvará todas as alterações do contexto.
        await _transactionRepository.SaveChangesAsync();

        // 8. Retornar o DTO da carteira atualizado
        return new WalletDto { WalletId = wallet.WalletId, Balance = wallet.Balance, UserId = wallet.UserId };
    }
}