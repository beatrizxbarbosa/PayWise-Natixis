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
    // O controller agora depende da INTERFACE do serviço, não mais do DbContext
    private readonly IWalletService _walletService;

    public WalletController(IWalletService walletService)
    {
        _walletService = walletService;
    }

    // GET: api/Wallet
    [HttpGet]
    [Authorize(Roles = "Admin")] //Aqui limita o acesso. Preciso confirmar se é "Admin" ou outro nome.
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<WalletDto>>> GetWallets()
    {
        // Delega toda a lógica para o serviço
        var wallets = await _walletService.GetAllWalletsAsync();
        return Ok(wallets);
    }

    // GET: api/Wallet/5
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

    // POST: api/Wallet
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [Authorize(Roles = "Admin")] //Só admin consegue criar carteira diretamente
    public async Task<ActionResult<WalletDto>> PostWallet(CreateWalletDto createDto)
    {
        var newWallet = await _walletService.CreateWalletAsync(createDto);

        return CreatedAtAction(nameof(GetWallet), new { id = newWallet.WalletId }, newWallet);
    }

    // PUT: api/Wallet/5
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [Authorize(Roles = "Admin")] // So adm pode atualizar saldo diretamente
    public async Task<IActionResult> PutWallet(int id, UpdateWalletDto updateDto)
    {
        var success = await _walletService.UpdateWalletAsync(id, updateDto);

        if (!success)
        {
            return NotFound();
        }

        return NoContent();
    }

    // DELETE: api/Wallet/5
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Authorize(Roles = "Admin")] // Só admin pode deletar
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
        // Extrai o UserId do token JWT do usuário autenticado
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
        {
            // Isso não deve acontecer com um token válido e bem formado, mas é uma salvaguarda.
            return Unauthorized("ID do usuário não encontrado no token de autenticação.");
        }

        var wallet = await _walletService.GetWallet(userId);
        if (wallet == null)
        {
            return NotFound($"Carteira não encontrada para o usuário com ID {userId}.");
        }

        return Ok(wallet);
    }


    [HttpPost("add-funds")]
    public async Task<ActionResult<WalletDto>> AddFundsToMyWallet([FromBody] AddFundsDto fundsDto)
    {
        // Extrai o UserId do token JWT do usuário autenticado
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
        {
            return Unauthorized("ID do usuário não encontrado no token de autenticação.");
        }

        try
        {
            var updatedWallet = await _walletService.AddFundsToWallet(userId, fundsDto);
            return Ok(updatedWallet);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message); // Erros de validação ou regras de negócio
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(500, ex.Message); // Erros inesperados, como carteira não encontrada
        }
    }

    [HttpPost("withdraw-funds")]
    public async Task<ActionResult<WalletDto>> WithdrawFundsFromMyWallet([FromBody] WithdrawDto withdrawDto)
    {
        // Extrai o UserId do token JWT do usuário autenticado
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
        {
            return Unauthorized("ID do usuário não encontrado no token de autenticação.");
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