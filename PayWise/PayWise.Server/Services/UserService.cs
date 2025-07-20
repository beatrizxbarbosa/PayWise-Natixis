using PayWise.Server.Dtos.User;
using PayWise.Server.Models;
using PayWise.Server.Interfaces;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserService(IUserRepository userRepository, IHttpContextAccessor httpContextAccessor)
    {
        _userRepository = userRepository;
        _httpContextAccessor = httpContextAccessor;
    }

    public int GetCurrentUserId()
    {
        var userIdStr = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdStr, out int userId) ? userId : 0;
    }

    public bool UserIsAdmin()
    {
        var currentUser = _httpContextAccessor.HttpContext?.User;

        if (currentUser?.Identity != null && currentUser.Identity.IsAuthenticated && currentUser.IsInRole("Admin"))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public async Task<UserProfileDto?> GetUserProfileAsync()
    {
        var user = await _userRepository.GetByIdAsync(GetCurrentUserId());
        if (user == null)
            return null;

        return new UserProfileDto
        {
            UserId = user.UserId,
            UserName = user.UserName,
            Email = user.Email,
            Phone = user.Phone,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Nif = user.Nif,
            DateOfBirth = user.DateOfBirth,
            UserRole = user.UserRole,
            UserStatus = user.UserStatus
        };
    }

    public async Task<bool> UpdateUserProfileAsync(int userId, UpdateUserDto dto)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            return false;

        user.Email = string.IsNullOrWhiteSpace(dto.Email) ? user.Email : dto.Email;
        user.UserName = string.IsNullOrWhiteSpace(dto.UserName) ? user.UserName : dto.UserName;
        user.Phone = string.IsNullOrWhiteSpace(dto.Phone) ? user.Phone : dto.Phone;
        user.Nif = string.IsNullOrWhiteSpace(dto.Nif) ? user.Nif : dto.Nif;
        user.UserRole = dto.UserRole == null ? user.UserRole : (UserRole)dto.UserRole;
        user.UserStatus = dto.UserStatus == null ? user.UserStatus : (UserStatus)dto.UserStatus;

        _userRepository.Update(user);
        return await _userRepository.SaveChangesAsync();
    }

    public async Task<bool> SetUserStatusAsync(int userId, UserStatusUpdateDto dto)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            return false;

        user.UserStatus = dto.UserStatus;

        _userRepository.Update(user);
        return await _userRepository.SaveChangesAsync();
    }

    public async Task<bool> ChangePasswordAsync(ChangePasswordDto dto)
    {
        var userId = GetCurrentUserId();
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            return false;

        var passwordHasher = new PasswordHasher<User>();
        var verifyResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.CurrentPassword);

        if (verifyResult == PasswordVerificationResult.Failed)
            return false;

        user.PasswordHash = passwordHasher.HashPassword(user, dto.NewPassword);
        _userRepository.Update(user);
        return await _userRepository.SaveChangesAsync();
    }
}
