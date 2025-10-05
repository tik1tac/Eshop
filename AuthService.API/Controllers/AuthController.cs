using Auth.Core.DTOs;
using Auth.Core.Interfaces.Auth;
using Auth.Core.Interfaces.User;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.API.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IUserRepository user;
        public AuthController(IAuthService authService, IUserRepository _user)
        {
            _authService = authService;
            user = _user;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login([FromBody] LoginReq login)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.LoginAsync(login);
            return Ok(result);
        }
        [HttpPost("reg")]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register([FromBody] RegisterReq reg)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.RegisterAsync(reg);
            return Ok(result);
        }
        [HttpPost("logout/{id}")]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Logout(Guid Id)
        {
            var userEnt= await user.GetUserByIdAsync(Id);
            await _authService.LogoutAsync(userEnt);
            return Ok();
        }
        [HttpPost("refreshToken")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RefreshToken([FromBody] TokenPair token)
        {
            var result= await _authService.RefreshTokenAsync(token.AccessToken);
            return Ok(result);
        }
    }
}
