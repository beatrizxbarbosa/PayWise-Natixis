using System;
using System.Collections.Generic;
using System.Threading.Tasks;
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

        public TransactionController(
            ITransactionService transactionService,
            IFraudDetectionService fraudService)
        {
            _transactionService = transactionService;
            _fraudService = fraudService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TransactionDto>>> GetTransactions()
        {
            var transactions = await _transactionService.GetAllTransactionsAsync();
            return Ok(transactions);
        }

        // GET: api/Transaction/5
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

        // POST: api/Transaction
        [HttpPost]
        public async Task<ActionResult<TransactionDto>> PostTransaction(CreateTransactionDto createDto)
        {
            if (_fraudService.IsHighAmount(createDto.Amount))
            {
                return BadRequest(new { message = "Transaction flagged as suspicious (high amount)" });
            }

            try
            {
                var newTransaction = await _transactionService.CreateTransactionAsync(createDto);

                if (newTransaction == null)
                {
                    return NotFound("Wallet not found.");
                }

                return CreatedAtAction(nameof(GetTransaction), new { id = newTransaction.TransactionId }, newTransaction);
            }
            catch (InvalidOperationException ex)
            {
                // Retorna um erro 400 com a mensagem da exceção
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/Transaction/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTransaction(int id, UpdateTransactionDto updateDto)
        {
            var result = await _transactionService.UpdateTransactionAsync(id, updateDto);
            if (!result)
            {
                return NotFound(); // Retorna 404 se a transação não for encontrada
            }
            return NoContent(); // Retorna 204 No Content em caso de sucesso
        }

        // DELETE: api/Transaction/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTransaction(int id)
        {
            var result = await _transactionService.DeleteTransactionAsync(id);
            if (!result)
            {
                return NotFound(); // Retorna 404 se a transação não for encontrada
            }
            return NoContent(); // Retorna 204 No Content em caso de sucesso
        }
    }
}