using PayWise.Server.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PayWise.Server.Dtos.User;
using PayWise.Server.Interfaces;
using PayWise.Server.Services;
using PayWise.Server.Dtos.Wallet;


namespace PayWise.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService, IWalletService walletService, IUserRepository userRepo) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<ActionResult<User>> Register(UserDto request)
        {

            var user = await authService.RegisterAsync(request);
            if (user is null)
                return BadRequest("Email already exists");

            var userEntity = await userRepo.GetByEmailAsync(user.Email);

            if (userEntity is null)
                return BadRequest("Email not found");

            await walletService.CreateWalletAsync(new CreateWalletDto
            {
                UserId = userEntity.UserId,
                Balance = 0
            });

            return Ok(user);
        }


        [HttpPost("login")]
        public async Task<ActionResult<object>> Login(UserLoginDto request)
        {
            var token = await authService.LoginAsync(request);
            if (token is null)
                return BadRequest("Invalid email or password");

            return Ok(new { token });
        }

        [Authorize]
        [HttpGet]
        public IActionResult AuthenticatedOnlyEndpoint()
        {
            return Ok("You are authenticated!");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin-only")]
        public IActionResult AdminOnlyEndpoint()
        {
            return Ok("You are an admin!");
        }
    }
}