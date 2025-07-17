// Em /Controllers/WalletController.cs

using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using PayWise.Server.Dtos.Wallet;
using PayWise.Server.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace PayWise.Server.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class WalletController : ControllerBase
{
    private readonly IWalletService _walletService;

    public WalletController(IWalletService walletService)
    {
        _walletService = walletService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<WalletDto>>> GetWallets()
    {
        var wallets = await _walletService.GetAllWalletsAsync();
        return Ok(wallets);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WalletDto>> GetWallet(int id)
    {
        var wallet = await _walletService.GetWalletByIdAsync(id);

        if (wallet == null)
        {
            return NotFound();
        }

        return Ok(wallet);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<WalletDto>> PostWallet(CreateWalletDto createDto)
    {
        var newWallet = await _walletService.CreateWalletAsync(createDto);

        return CreatedAtAction(nameof(GetWallet), new { id = newWallet.WalletId }, newWallet);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> PutWallet(int id, UpdateWalletDto updateDto)
    {
        var success = await _walletService.UpdateWalletAsync(id, updateDto);

        if (!success)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteWallet(int id)
    {
        var success = await _walletService.DeleteWalletAsync(id);

        if (!success)
        {
            return NotFound();
        }

        return NoContent();
    }
    

    [HttpGet("my-wallet")]
    public async Task<ActionResult<WalletDto>> GetMyWallet()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
        {
            return Unauthorized("User Id not found on identification token.");
        }

        var wallet = await _walletService.GetWallet(userId);
        if (wallet == null)
        {
            return NotFound($"Wallet not found for User Id {userId}.");
        }

        return Ok(wallet);
    }


    [HttpPost("add-funds")]
    public async Task<ActionResult<WalletDto>> AddFundsToMyWallet([FromBody] AddFundsDto fundsDto)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
        {
            return Unauthorized("User Id not found on identification token.");
        }

        try
        {
            var updatedWallet = await _walletService.AddFundsToWallet(userId, fundsDto);
            return Ok(updatedWallet);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPost("withdraw-funds")]
    public async Task<ActionResult<WalletDto>> WithdrawFundsFromMyWallet([FromBody] WithdrawDto withdrawDto)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
        {
            return Unauthorized("User Id not found on identification token.");
        }

        try
        {
            var updatedWallet = await _walletService.WithdrawFundsFromWallet(userId, withdrawDto);
            return Ok(updatedWallet);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message); 
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}