// Em /Interfaces/IUserBankRepository.cs
using PayWise.Server.Models;
using System.Threading.Tasks;

namespace PayWise.Server.Repositories;

public interface IUserBankRepository
{
    /// <summary>
    /// Verifica se uma conta bancária específica está vinculada a um usuário.
    /// </summary>
    /// <param name="userId">O ID do usuário.</param>
    /// <param name="bankId">O ID do banco.</param>
    /// <returns>True se a vinculação existir, caso contrário, false.</returns>
    Task<bool> ExistsUserBankAsync(int userId, int bankId);

    /// <summary>
    /// Busca uma vinculação UserBank específica.
    /// </summary>
    /// <param name="userId">O ID do usuário.</param>
    /// <param name="bankId">O ID do banco.</param>
    /// <returns>A entidade UserBank se encontrada, caso contrário, null.</returns>
    Task<UserBank?> GetUserBankAsync(int userId, int bankId);

    /// <summary>
    /// Busca todas as vinculações bancárias para um usuário específico.
    /// </summary>
    /// <param name="userId">O ID do usuário.</param>
    /// <returns>Uma coleção de UserBank vinculados ao usuário.</returns>
    Task<IEnumerable<UserBank>> GetUserBanksByUserIdAsync(int userId);

    /// <summary>
    /// Adiciona uma nova vinculação entre um usuário e um banco.
    /// </summary>
    /// <param name="userBank">A entidade UserBank a ser adicionada.</param>
    Task AddAsync(UserBank userBank);

    /// <summary>
    /// Marca uma vinculação UserBank para ser atualizada.
    /// </summary>
    /// <param name="userBank">A entidade UserBank a ser atualizada.</param>
    void Update(UserBank userBank);

    /// <summary>
    /// Marca uma vinculação UserBank para ser removida.
    /// </summary>
    /// <param name="userBank">A entidade UserBank a ser removida.</param>
    void Delete(UserBank userBank);

    /// <summary>
    /// Salva todas as alterações pendentes no banco de dados.
    /// </summary>
    /// <returns>True se as alterações foram salvas com sucesso, caso contrário, false.</returns>
    Task<bool> SaveChangesAsync();
}
