// Em /Controllers/UserBankController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PayWise.Server.Dtos.UserBank;
using PayWise.Server.Interfaces;
using System.Security.Claims;


namespace PayWise.Server.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize] // Protege todos os endpoints, exigindo autenticação
public class UserBankController : ControllerBase
{
    private readonly IUserBankService _userBankService;

    public UserBankController(IUserBankService userBankService)
    {
        _userBankService = userBankService;
    }

    // GET: api/UserBank/my-accounts
    [HttpGet("my-accounts")]
    public async Task<IActionResult> GetUserBankAccounts()
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var bankAccounts = await _userBankService.GetUserBankAccountsAsync(userId.Value);
        return Ok(bankAccounts);
    }

    // POST: api/UserBank/link
    [HttpPost("link")]
    public async Task<IActionResult> LinkBankAccount([FromBody] CreateUserBankDto userBankDto)
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var result = await _userBankService.LinkBankAccountAsync(userId.Value, userBankDto);
        if (result == null)
        {
            return Conflict("This bank account is already linked.");
        }
        return Ok("Bank account linked successfully.");
    }
    
    // PUT: api/UserBank/set-main/{bankId}
    [HttpPut("set-main/{bankId}")]
    public async Task<IActionResult> SetMainBankAccount(int bankId)
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var success = await _userBankService.SetMainBankAccountAsync(userId.Value, bankId);
        if (!success)
        {
            return NotFound("Linked bank account not found.");
        }
        return NoContent();
    }

    // DELETE: api/UserBank/unlink/{bankId}
    [HttpDelete("unlink/{bankId}")]
    public async Task<IActionResult> UnlinkBankAccount(int bankId)
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var success = await _userBankService.UnlinkBankAccountAsync(userId.Value, bankId);
        if (!success)
        {
            return NotFound("Linked bank account not found.");
        }
        return NoContent();
    }
    
    private int? GetCurrentUserId()
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString))
            return null;
        
        return int.Parse(userIdString);
    }
}