using PayWise.Server.Dtos.User;
using PayWise.Server.Models;
using System.Threading.Tasks;

namespace PayWise.Server.Interfaces
{
    public interface IUserService
    {
        int GetCurrentUserId();
        bool UserIsAdmin();
        Task<UserProfileDto?> GetUserProfileAsync();
        Task<bool> UpdateUserProfileAsync(int userId, UpdateUserDto updateDto);
        Task<bool> SetUserStatusAsync(int userId, UserStatusUpdateDto status);
        Task<bool> ChangePasswordAsync(ChangePasswordDto changePassword);
    }
}
