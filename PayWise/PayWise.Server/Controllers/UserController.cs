// Controllers/UserController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PayWise.Server.Dtos.User;
using PayWise.Server.Interfaces;
using PayWise.Server.Models;


[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly PayWiseContext _context;

    public UserController(IUserService userService, PayWiseContext context)
    {
        _userService = userService;
        _context = context;
    }

    [HttpGet("")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _context.Users.ToListAsync();

        return Ok(users);
    }

    [HttpGet("profile")]
    public async Task<ActionResult<UserProfileDto>> GetUserProfile()
    {
        var profile = await _userService.GetUserProfileAsync();
        if (profile == null) return BadRequest(new { message = "User profile not found" });
        return Ok(profile);
    }

    [HttpPut("profile")]
    public async Task<IActionResult> UpdateUserProfile([FromBody] UpdateUserDto dto)
    {
        var success = await _userService.UpdateUserProfileAsync(dto);
        return success ? Ok(new { message = "User profile updated" }) : BadRequest(new { message = "Update user failed" });

    }

    [HttpPost("status")]
    public async Task<IActionResult> SetUserStatus([FromBody] UserStatusUpdateDto dto)
    {
        var success = await _userService.SetUserStatusAsync(dto);
        return success ? Ok(new { message = $"User set to {dto.UserStatus}" }) : BadRequest(new { message = "Failed to update user status" });
    }

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        var success = await _userService.ChangePasswordAsync(dto);
        return success
            ? Ok(new { message = "Password changed successfully" })
            : BadRequest(new { message = "Invalid current password or change failed" });
    }
}
