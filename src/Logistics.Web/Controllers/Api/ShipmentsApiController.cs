using System.Security.Claims;
using Logistics.Application.Shipments;
using Logistics.Domain.Enums;
using Logistics.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Web.Controllers.Api;

// API REST para cliente y conductor. Autenticación por JWT.
// Devuelve JSON (return Ok), ideal para móvil y consultas externas.
[ApiController]
[Route("api/shipments")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class ShipmentsApiController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly CreateShipmentHandler _create;
    public ShipmentsApiController(AppDbContext db, CreateShipmentHandler create)
    { _db = db; _create = create; }

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);

    // CLIENTE crea solicitud (REST)
    public record CreateReq(string PickupPoint, string DeliveryPoint, string GoodsType,
        decimal WeightKg, string? Notes, double DistanceKm, DateTime StartUtc, DateTime EndUtc, ShipmentPriority Priority);

    [HttpPost]
    [Authorize(Roles = "Client")]
    public async Task<IActionResult> Create(CreateReq r)
    {
        var s = await _create.HandleAsync(new CreateShipmentCommand(UserId, r.PickupPoint, r.DeliveryPoint,
            r.GoodsType, r.WeightKg, r.Notes, r.DistanceKm, r.StartUtc, r.EndUtc, r.Priority));
        return Ok(new { s.Id, s.TrackingNumber, s.Cost, status = s.Status.ToString() });
    }

    // CLIENTE/CONDUCTOR consultan tracking (REST)
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var s = await _db.Shipments.Include(x => x.Events).Include(x => x.Route)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (s is null) return NotFound();
        return Ok(new {
            s.TrackingNumber, status = s.Status.ToString(), estimatedDelivery = s.ScheduledEndUtc,
            history = s.Events.OrderBy(e => e.CreatedAtUtc).Select(e => new { e.EventType, e.Description, e.CreatedAtUtc })
        });
    }

    // CONDUCTOR ve sus entregas asignadas (REST)
    [HttpGet("assigned")]
    [Authorize(Roles = "Driver")]
    public async Task<IActionResult> Assigned()
    {
        var list = await _db.Shipments.Where(s => s.Status == ShipmentStatus.Assigned)
            .Select(s => new { s.Id, s.TrackingNumber, s.DeliveryPoint, priority = s.Priority.ToString() })
            .ToListAsync();
        return Ok(list);
    }
}
