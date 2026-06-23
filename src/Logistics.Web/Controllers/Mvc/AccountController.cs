using System.Security.Claims;
using Logistics.Infrastructure.Persistence;
using Logistics.Web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Web.Controllers.Mvc;

// MVC: login con COOKIE para los paneles internos (operador/admin).
// Convive con el login JWT de la API. Cada cara usa el esquema que le toca.
public class AccountController : Controller
{
    private readonly AppDbContext _db;
    public AccountController(AppDbContext db) => _db = db;

    [HttpGet]
    public IActionResult Login() => View(new LoginViewModel());

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel m)
    {
        if (!ModelState.IsValid) return View(m);
        var u = await _db.Users.FirstOrDefaultAsync(x => x.Email == m.Email && x.IsActive);
        if (u is null || !BCrypt.Net.BCrypt.Verify(m.Password, u.PasswordHash))
        {
            ModelState.AddModelError("", "Correo o contraseña incorrectos.");
            return View(m);
        }
        // Solo operador y admin entran a los paneles internos.
        if (u.Role is not (Domain.Enums.UserRole.Operator or Domain.Enums.UserRole.Admin))
        {
            ModelState.AddModelError("", "Este panel es solo para operadores y administradores.");
            return View(m);
        }
        var claims = new List<Claim> {
            new(ClaimTypes.NameIdentifier, u.Id.ToString()),
            new(ClaimTypes.Name, u.FullName),
            new(ClaimTypes.Role, u.Role.ToString()) };
        var id = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(id));
        return RedirectToAction("Index", "Dashboard");
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }
}
