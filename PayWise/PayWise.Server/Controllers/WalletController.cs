// Em /Controllers/WalletController.cs

using Microsoft.AspNetCore.Mvc;
using PayWise.Server.Dtos.Wallet;
using PayWise.Server.Services;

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
}