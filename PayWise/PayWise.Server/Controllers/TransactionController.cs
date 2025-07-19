using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PayWise.Server.Dtos.Transaction;
using PayWise.Server.Interfaces;

namespace PayWise.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionService _transactionService;
        private readonly IFraudDetectionService _fraudService;
        private readonly IWalletRepository _walletRepository;

        public TransactionController(
            ITransactionService transactionService,
            IFraudDetectionService fraudService,
            IWalletRepository walletRepository
            )
        {
            _transactionService = transactionService;
            _fraudService = fraudService;
            _walletRepository = walletRepository;

        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TransactionDto>>> GetTransactions()
        {
            var transactions = await _transactionService.GetAllTransactionsAsync();
            return Ok(transactions);
        }

        [Authorize]
        [HttpGet("my")]
        public async Task<ActionResult<IEnumerable<TransactionDto>>> GetMyTransactions()
        {
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

            var transactions = await _transactionService.GetTransactionsByUserIdAsync(userId);
            return Ok(transactions);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TransactionDto>> GetTransaction(int id)
        {
            var transaction = await _transactionService.GetTransactionByIdAsync(id);
            if (transaction == null)
            {
                return NotFound();
            }
            return Ok(transaction);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTransaction([FromBody] CreateTransactionDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("User ID not found in token.");

            int userId = int.Parse(userIdClaim.Value);

            var senderWallet = await _walletRepository.GetByUserIdAsync(userId);
            if (senderWallet == null)
                return NotFound("Sender wallet not found.");

            try
            {
                var transaction = await _transactionService.CreateTransactionAsync(createDto, senderWallet.WalletId);
                return Ok(transaction);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutTransaction(int id, UpdateTransactionDto updateDto)
        {
            var result = await _transactionService.UpdateTransactionAsync(id, updateDto);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTransaction(int id)
        {
            var result = await _transactionService.DeleteTransactionAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}