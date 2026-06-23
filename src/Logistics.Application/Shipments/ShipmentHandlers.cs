using Logistics.Application.Abstractions;
using Logistics.Domain.Entities;
using Logistics.Domain.Enums;
using Logistics.Domain.Exceptions;
using Logistics.Domain.Services;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Application.Shipments;

// ====================================================================
//  PIEZA CLAVE DEL HÍBRIDO
//  Estos casos de uso son agnósticos a la interfaz. Da igual si la
//  petición llega por la API REST (cliente/conductor) o por un
//  controlador MVC (operador/admin): ambos llaman a los MISMOS handlers.
//  La lógica de negocio se escribe UNA vez y se reutiliza en las dos caras.
// ====================================================================

public record CreateShipmentCommand(Guid ClientId, string PickupPoint, string DeliveryPoint,
    string GoodsType, decimal WeightKg, string? Notes, double DistanceKm,
    DateTime StartUtc, DateTime EndUtc, ShipmentPriority Priority);

public class CreateShipmentHandler
{
    private readonly IAppDbContext _db;
    private readonly IPricingService _pricing;
    private readonly INotificationService _notify;
    public CreateShipmentHandler(IAppDbContext db, IPricingService pricing, INotificationService notify)
    { _db = db; _pricing = pricing; _notify = notify; }

    public async Task<Shipment> HandleAsync(CreateShipmentCommand c, CancellationToken ct = default)
    {
        var route = new Route { Origin = c.PickupPoint, Destination = c.DeliveryPoint,
            EstimatedDistanceKm = c.DistanceKm, EstimatedMinutes = (int)(c.DistanceKm / 50.0 * 60) };
        var s = new Shipment
        {
            TrackingNumber = $"SHP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpper()}",
            ClientId = c.ClientId, PickupPoint = c.PickupPoint, DeliveryPoint = c.DeliveryPoint,
            GoodsType = c.GoodsType, WeightKg = c.WeightKg, Notes = c.Notes, Priority = c.Priority,
            ScheduledStartUtc = c.StartUtc, ScheduledEndUtc = c.EndUtc, Route = route,
            Cost = _pricing.CalculateCost(c.DistanceKm, c.WeightKg, c.Priority)
        };
        s.Events.Add(new ShipmentEvent { ShipmentId = s.Id, EventType = "ShipmentCreated",
            Description = "Envío creado.", ActorUserId = c.ClientId });
        _db.Shipments.Add(s);
        await _db.SaveChangesAsync(ct);
        await _notify.NotifyAsync("ShipmentCreated", c.ClientId, s.TrackingNumber, ct);
        return s;
    }
}

public record AssignShipmentCommand(Guid ShipmentId, Guid DriverId, Guid VehicleId, Guid OperatorId);

public class AssignShipmentHandler
{
    private readonly IAppDbContext _db;
    private readonly DriverSchedulingService _scheduling;
    private readonly INotificationService _notify;
    public AssignShipmentHandler(IAppDbContext db, DriverSchedulingService scheduling, INotificationService notify)
    { _db = db; _scheduling = scheduling; _notify = notify; }

    public async Task HandleAsync(AssignShipmentCommand c, CancellationToken ct = default)
    {
        var s = await _db.Shipments.FirstOrDefaultAsync(x => x.Id == c.ShipmentId, ct)
            ?? throw new DomainException("Envío no encontrado.");
        var v = await _db.Vehicles.FirstOrDefaultAsync(x => x.Id == c.VehicleId, ct)
            ?? throw new DomainException("Vehículo no encontrado.");
        if (s.WeightKg > v.MaxLoadKg)
            throw new DomainException($"El peso ({s.WeightKg}kg) supera la capacidad ({v.MaxLoadKg}kg).");

        var active = await _db.Shipments.Where(x => x.DriverId == c.DriverId &&
            (x.Status == ShipmentStatus.Assigned || x.Status == ShipmentStatus.InTransit)).ToListAsync(ct);
        _scheduling.EnsureNoOverlap(active, s.ScheduledStartUtc, s.ScheduledEndUtc);

        s.DriverId = c.DriverId; s.VehicleId = c.VehicleId; s.Status = ShipmentStatus.Assigned;
        s.UpdatedAtUtc = DateTime.UtcNow;
        s.Events.Add(new ShipmentEvent { ShipmentId = s.Id, EventType = "ShipmentAssigned",
            Description = $"Asignado al conductor {c.DriverId}.", ActorUserId = c.OperatorId });
        await _db.SaveChangesAsync(ct);
        await _notify.NotifyAsync("ShipmentAssigned", s.ClientId, s.TrackingNumber, ct);
    }
}
