using PayWise.Server.Dto;
using PayWise.Server.Models;


namespace PayWise.Server.Services
{
    public interface IAuthService
    {
        Task<User?> RegisterAsync(UserDto request);
        Task<string?> LoginAsync(UserDto request);
    }
}
