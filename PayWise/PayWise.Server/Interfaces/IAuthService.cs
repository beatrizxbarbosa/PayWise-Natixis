using PayWise.Server.Dtos.User;
using PayWise.Server.Models;


namespace PayWise.Server.Interfaces
{
    public interface IAuthService
    {
        Task<User?> RegisterAsync(UserDto request);
        Task<string?> LoginAsync(UserDto request);
    }
}
