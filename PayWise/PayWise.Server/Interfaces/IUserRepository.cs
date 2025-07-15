using PayWise.Server.Models;

namespace PayWise.Server.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(int id);
        void Update(User user);
        Task<bool> SaveChangesAsync();
    }

}
