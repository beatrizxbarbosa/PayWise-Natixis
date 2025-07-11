// Controllers/UserController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PayWise.Server.Dtos.User;
using PayWise.Server.Interfaces;
using PayWise.Server.Services;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("profile")]
    public async Task<ActionResult<UserProfileDto>> GetUserProfile()
    {
        var profile = await _userService.GetUserProfileAsync();
        if (profile == null) return NotFound();
        return Ok(profile);
    }

    [HttpPut("profile")]
    public async Task<IActionResult> UpdateUserProfile([FromBody] UpdateUserDto dto)
    {
        var success = await _userService.UpdateUserProfileAsync(dto);
        return success ? Ok(new { message = "Profile updated" }) : BadRequest(new { message = "Update failed" });

    }

    [HttpPost("deactivate")]
    public async Task<IActionResult> DeactivateUser()
    {
        var success = await _userService.DeactivateUserAsync();
        return success ? NoContent() : NotFound();
    }
}
