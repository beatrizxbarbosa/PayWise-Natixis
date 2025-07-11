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
        // 1. O controller agora depende da INTERFACE do serviço
        private readonly ITransactionService _transactionService;

        // 2. O construtor agora PEDE uma instância de algo que implemente ITransactionService
        public TransactionController(ITransactionService transactionService)
        {
            _transactionService = transactionService; // <-- O sistema entrega o TransactionService
        }

        // 3. Os métodos usam o _transactionService para executar a lógica
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TransactionDto>>> GetTransactions()
        {
            // Se o construtor não for alterado, a variável _transactionService NUNCA será inicializada.
            // Esta linha daria um erro de "NullReferenceException" porque _transactionService seria null.
            var transactions = await _transactionService.GetAllTransactionsAsync();
            return Ok(transactions);
        }
    }
}
