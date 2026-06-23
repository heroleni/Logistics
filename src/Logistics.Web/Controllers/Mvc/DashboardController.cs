using ClosedXML.Excel;
using Logistics.Domain.Enums;
using Logistics.Infrastructure.Persistence;
using Logistics.Web.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Web.Controllers.Mvc;

// MVC: el panel del OPERADOR. Vistas Razor renderizadas en servidor.
// Aquí brilla MVC: dashboards y reportes administrativos.
[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "Operator,Admin")]
public class DashboardController : Controller
{
    private readonly AppDbContext _db;
    public DashboardController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var all = await _db.Shipments.ToListAsync();
        var vm = new DashboardViewModel
        {
            Total = all.Count,
            Delivered = all.Count(s => s.Status == ShipmentStatus.Delivered),
            Pending = all.Count(s => s.Status is ShipmentStatus.Created or ShipmentStatus.Assigned),
            InReview = all.Count(s => s.Status == ShipmentStatus.PendingReview),
            Incidents = all.Count(s => s.Status == ShipmentStatus.Incident)
        };
        return View(vm);
    }

    // Listado de envíos para el operador (vista Razor)
    public async Task<IActionResult> Shipments()
    {
        var list = await _db.Shipments.Include(s => s.Client).Include(s => s.Driver).ThenInclude(d => d!.User)
            .OrderByDescending(s => s.CreatedAtUtc).ToListAsync();
        return View(list);
    }

    // Exportación a Excel (requisito del operador)
    public async Task<IActionResult> Export()
    {
        var data = await _db.Shipments.Include(s => s.Client).Include(s => s.Route).ToListAsync();
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Envios");
        var headers = new[] { "Guía", "Cliente", "Origen", "Destino", "Estado", "Costo" };
        for (int i = 0; i < headers.Length; i++) ws.Cell(1, i + 1).Value = headers[i];
        int row = 2;
        foreach (var s in data)
        {
            ws.Cell(row, 1).Value = s.TrackingNumber;
            ws.Cell(row, 2).Value = s.Client?.FullName ?? "-";
            ws.Cell(row, 3).Value = s.Route?.Origin ?? "-";
            ws.Cell(row, 4).Value = s.Route?.Destination ?? "-";
            ws.Cell(row, 5).Value = s.Status.ToString();
            ws.Cell(row, 6).Value = s.Cost;
            row++;
        }
        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"reporte_{DateTime.UtcNow:yyyyMMdd}.xlsx");
    }
}
