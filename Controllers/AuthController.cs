using JwtAuthDotnet10.Entities;
using JwtAuthDotnet10.Models;
using JwtAuthDotnet10.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuthDotnet10.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(AuthService authService) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<ActionResult<User>> Register(UserDto req)
        {
            var user = await authService.RegisterAsync(req);
            if (user is null)
                return BadRequest("user already exists");

            return Ok(user);
        }

        [HttpPost("login")]
        public async Task<ActionResult<TokenResponseDto>> Login(UserDto req)
        {
            var tokens = await authService.LoginAsync(req);
            if (tokens is null)
                return BadRequest("Invalide username or password");
            return Ok(tokens);
        }

        [HttpPost("refresh-token")]
        public async Task<ActionResult<TokenResponseDto>> RefreshToken(RefreshTokenRequestDto req)
        {
            var result = await authService.RefreshTokensAsync(req);
            if (result is null || result.AccessToken is null || result.RefreshToken is null)
            {
                return Unauthorized("invalid refresh token");
            }
            return Ok(result);
        }

        [Authorize]
        [HttpGet]
        public IActionResult AuthenticatedOnlyEndpoint()
        {
            return Ok("ypu are authenticated");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin-only ")]
        public IActionResult AdminOnlyEndpoint()
        {
            return Ok("ypu are admin");
        }
    }
}
