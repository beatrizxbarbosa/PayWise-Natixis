using PayWise.Server.Dtos.User;
using PayWise.Server.Models;
using System.Threading.Tasks;

namespace PayWise.Server.Interfaces
{
    public interface IUserService
    {
        Task<UserProfileDto?> GetUserProfileAsync();
        Task<bool> UpdateUserProfileAsync(UpdateUserDto updateDto);
        Task<bool> SetUserStatusAsync(UserStatusUpdateDto status);
        Task<bool> ChangePasswordAsync(ChangePasswordDto changePassword);
    }
}
