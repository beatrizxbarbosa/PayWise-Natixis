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
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateUserProfile([FromBody] UpdateUserDto dto)
    {
        if (!ModelState.IsValid || dto == null)
            return BadRequest(ModelState);

        int id = _userService.GetCurrentUserId();
        if (id == 0) return NotFound(new { message = "Invalid user ID" });

        if (!_userService.UserIsAdmin())
        {
            dto.UserRole = null;
            dto.UserStatus = null;
        }

        var success = await _userService.UpdateUserProfileAsync(id, dto);
        return success ? Ok(new { message = "User profile updated" }) : BadRequest(new { message = "Update user failed" });

    }

    [HttpPut("profile/{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]

    public async Task<IActionResult> UpdateUserProfile(int id, [FromBody] UpdateUserDto dto)
    {
        if (!ModelState.IsValid || dto == null)
            return BadRequest(ModelState);

        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }

        var success = await _userService.UpdateUserProfileAsync(id, dto);
        return success ? Ok(new { message = "User profile updated" }) : BadRequest(new { message = "Update user failed" });
    }

    [HttpPost("status/{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SetUserStatus(int id, [FromBody] UserStatusUpdateDto dto)
    {

        if (!ModelState.IsValid || dto == null)
            return BadRequest(ModelState);

        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }

        var success = await _userService.SetUserStatusAsync(id, dto);
        return success ? Ok(new { message = "User profile updated" }) : BadRequest(new { message = "Update user failed" });
        
    }

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        var success = await _userService.ChangePasswordAsync(dto);
        return success
            ? Ok(new { message = "Password changed successfully" })
            : BadRequest(new { message = "Invalid current password or change failed" });
    }
}
