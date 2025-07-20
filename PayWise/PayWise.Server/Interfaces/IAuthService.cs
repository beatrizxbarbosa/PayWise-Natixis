using PayWise.Server.Dtos.User;
using PayWise.Server.Models;


namespace PayWise.Server.Interfaces
{
    public interface IAuthService
    {
        Task<UserProfileDto?> RegisterAsync(UserDto request);
        Task<string?> LoginAsync(UserLoginDto request);
    }
}
