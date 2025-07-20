using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PayWise.Server.Models;
using PayWise.Server.Dtos.UserBank;

namespace PayWise.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BankController : ControllerBase
    {
        private readonly PayWiseContext _context;

        public BankController(PayWiseContext context)
        {
            _context = context;
        }

        [HttpGet("user/{userId}/details")]
        public async Task<ActionResult<IEnumerable<UserBankDetailsDto>>> GetUserBankDetails(int userId)
        {
            var userBankDetails = await _context.UserBanks
                                                .Where(ub => ub.UserId == userId)
                                                .Include(ub => ub.Bank)
                                                .Select(ub => new UserBankDetailsDto
                                                {
                                                    BankId = ub.BankId,
                                                    BankName = ub.Bank.BankName,
                                                    IsMainAccount = ub.IsMainAccount ?? false 
                                                })
                                                .ToListAsync();

            if (!userBankDetails.Any())
            {
                return Ok(new List<UserBankDetailsDto>());
            }
            return Ok(userBankDetails);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Bank>>> GetBanks()
        {
            return await _context.Banks.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Bank>> GetBank(int id)
        {
            var bank = await _context.Banks.FindAsync(id);

            if (bank == null)
            {
                return NotFound();
            }

            return bank;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutBank(int id, Bank bank)
        {
            if (id != bank.BankId)
            {
                return BadRequest();
            }

            _context.Entry(bank).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BankExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<Bank>> PostBank(Bank bank)
        {
            _context.Banks.Add(bank);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetBank", new { id = bank.BankId }, bank);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBank(int id)
        {
            var bank = await _context.Banks.FindAsync(id);
            if (bank == null)
            {
                return NotFound();
            }

            _context.Banks.Remove(bank);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool BankExists(int id)
        {
            return _context.Banks.Any(e => e.BankId == id);
        }
    }
}
