using PayWise.Server.Dtos.User;
using System.Threading.Tasks;

namespace PayWise.Server.Interfaces
{
    public interface IUserService
    {
        Task<UserProfileDto?> GetUserProfileAsync();
        Task<bool> UpdateUserProfileAsync(UpdateUserDto updateDto);
        Task<bool> DeactivateUserAsync();
    }
}
