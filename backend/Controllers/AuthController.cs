using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Eventra.DTOs.Auth;
using Eventra.Models;
using Eventra.Services.Interfaces;
using System.Security.Claims;

namespace Eventra.Controllers
{
    // ─── helpers ────────────────────────────────────────────────
    [ApiController]
    public abstract class BaseController : ControllerBase
    {
        protected Guid CurrentUserId =>
            Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        protected string CurrentRole =>
            User.FindFirstValue(ClaimTypes.Role)!;
    }

    [Route("api/auth")]
    public class AuthController : BaseController
    {
        private readonly IAuthService _auth;
        public AuthController(IAuthService auth) => _auth = auth;

        /// POST /api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var result = await _auth.RegisterAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// POST /api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _auth.LoginAsync(dto);
            return result.Success ? Ok(result) : Unauthorized(result);
        }

        /// GET /api/auth/me
        [HttpGet("me")]
        [Authorize]
        public IActionResult Me() => Ok(new
        {
            UserId = CurrentUserId,
            Role = CurrentRole,
            FullName = User.FindFirstValue("FullName"),
            Email = User.FindFirstValue(ClaimTypes.Email),
        });
    }
}
