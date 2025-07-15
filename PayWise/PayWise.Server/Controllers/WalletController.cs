// Em /Controllers/WalletController.cs

using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using PayWise.Server.Dtos.Wallet;
using PayWise.Server.Interfaces;

namespace PayWise.Server.Controllers;

[Route("api/[controller]")]
[ApiController]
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
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<WalletDto>>> GetWallets()
    {
        // Delega toda a lógica para o serviço
        var wallets = await _walletService.GetAllWalletsAsync();
        return Ok(wallets);
    }

    // GET: api/Wallet/5
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WalletDto>> GetWallet(int id)
    {
        var wallet = await _walletService.GetWalletByIdAsync(id);

        if (wallet == null)
        {
            // O serviço lida com a lógica de encontrar; o controller apenas reage ao resultado
            return NotFound();
        }

        return Ok(wallet);
    }

    // POST: api/Wallet
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<WalletDto>> PostWallet(CreateWalletDto createDto)
    {
        // O controller recebe o DTO de criação
        var newWallet = await _walletService.CreateWalletAsync(createDto);

        // Retorna um status 201 Created com a localização do novo recurso e o objeto criado
        return CreatedAtAction(nameof(GetWallet), new { id = newWallet.WalletId }, newWallet);
    }

    // PUT: api/Wallet/5
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PutWallet(int id, UpdateWalletDto updateDto)
    {
        var success = await _walletService.UpdateWalletAsync(id, updateDto);

        if (!success)
        {
            // O serviço retorna false se a carteira não existir
            return NotFound();
        }

        // Retorna um status 204 NoContent em caso de sucesso na atualização
        return NoContent();
    }

    // DELETE: api/Wallet/5
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteWallet(int id)
    {
        var success = await _walletService.DeleteWalletAsync(id);

        if (!success)
        {
            return NotFound();
        }

        return NoContent();
    }
    
    /// Obtém os detalhes da carteira do usuário autenticado.
    /// <returns>Os detalhes da carteira (ID e saldo).</returns>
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

    /// Adiciona fundos à carteira do usuário autenticado a partir de uma conta bancária vinculada.
    /// <param name="fundsDto">Dados do depósito, incluindo valor e ID do banco.</param>
    /// <returns>Os detalhes atualizados da carteira.</returns>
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

    /// Saca fundos da carteira do usuário autenticado para uma conta bancária vinculada.
    /// <param name="withdrawDto">Dados do saque, incluindo valor e ID do banco de destino.</param>
    /// <returns>Os detalhes atualizados da carteira.</returns>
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
            return BadRequest(ex.Message); // Erros de validação, saldo insuficiente, ou regras de negócio
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(500, ex.Message); // Erros inesperados, como carteira não encontrada
        }
    }
}