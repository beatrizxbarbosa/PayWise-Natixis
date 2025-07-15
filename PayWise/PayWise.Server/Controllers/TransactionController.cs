using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PayWise.Server.Models;
using PayWise.Server.Repositories;
using PayWise.Server.Services;
using PayWise.Server.Dtos.Transaction;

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

        [HttpPost]
        public async Task<IActionResult> CreateTransaction([FromBody] CreateTransactionDto dto)
        {
            if (_fraudService.IsHighAmount(dto.Amount))
            {
                return BadRequest(new { message = "Transaction flagged as suspicious (high amount)" });
            }

            var transaction = await _transactionService.CreateTransactionAsync(dto);
            if (transaction == null)
                return BadRequest(new { message = "Transaction failed" });

            return Ok(new { message = "Transaction created successfully", transaction });
        }

    }
}
