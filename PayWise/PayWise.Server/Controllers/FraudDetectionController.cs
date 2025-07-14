using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using PayWise.Server.Dtos.FraudEvent;

namespace PayWise.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FraudDetectionController : ControllerBase
    {
        [Authorize] //(Roles = "Admin")
        [HttpPost("check-fraud")]
        public async Task<IActionResult> CheckFraud([FromBody] List<FraudEventDto> events)
        {
            var service = new FraudDetectionService();
            var result = await service.CheckForFraudAsync(events);
            return Ok(result);
        }
    }
}
