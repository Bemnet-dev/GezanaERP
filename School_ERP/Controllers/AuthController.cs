using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolERP.DTOs;
using SchoolERP.Services;

namespace SchoolERP.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken ct) =>
        Ok(await _auth.LoginAsync(request, ct));

    [HttpPost("register")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken ct)
    {
        await _auth.RegisterAsync(request, ct);
        return StatusCode(StatusCodes.Status201Created);
    }

    //[HttpGet("hash/{password}")]
    //[AllowAnonymous]
    //public IActionResult Hash(string password) =>
    // Ok(new Microsoft.AspNetCore.Identity.PasswordHasher<SchoolERP.Models.User>()
    //     .HashPassword(null!, password));
}