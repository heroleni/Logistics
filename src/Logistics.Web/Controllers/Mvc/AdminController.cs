using Logistics.Domain.Enums;
using Logistics.Infrastructure.Persistence;
using Logistics.Web.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Web.Controllers.Mvc;

// MVC: el panel del ADMINISTRADOR. Dashboard financiero con vistas Razor.
[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "Admin")]
public class AdminController : Controller
{
    private readonly AppDbContext _db;
    public AdminController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var shipments = await _db.Shipments.ToListAsync();
        var vm = new FinanceViewModel
        {
            TotalRevenue = shipments.Where(s => s.Status == ShipmentStatus.Delivered).Sum(s => s.Cost),
            PendingRevenue = shipments.Where(s => s.Status != ShipmentStatus.Delivered && s.Status != ShipmentStatus.Cancelled).Sum(s => s.Cost),
            ShipmentCount = shipments.Count,
            AvgTicket = shipments.Any() ? Math.Round(shipments.Average(s => s.Cost), 2) : 0
        };
        return View(vm);
    }
}
