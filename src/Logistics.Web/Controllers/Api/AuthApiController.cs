using Logistics.Application.Abstractions;
using Logistics.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Web.Controllers.Api;

// API REST: devuelve JSON + JWT. La consumen cliente y conductor
// (apps móviles, integraciones externas). Ruta: /api/auth/login
[ApiController]
[Route("api/auth")]
public class AuthApiController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IJwtTokenGenerator _jwt;
    public AuthApiController(AppDbContext db, IJwtTokenGenerator jwt) { _db = db; _jwt = jwt; }

    public record LoginRequest(string Email, string Password);

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        var u = await _db.Users.FirstOrDefaultAsync(x => x.Email == req.Email && x.IsActive);
        if (u is null || !BCrypt.Net.BCrypt.Verify(req.Password, u.PasswordHash))
            return Unauthorized(new { message = "Credenciales inválidas." });
        return Ok(new { token = _jwt.Generate(u.Id, u.Email, u.Role), role = u.Role.ToString() });
    }
}
