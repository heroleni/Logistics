using Logistics.Domain.Entities;
using Logistics.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Application.Abstractions;

public interface IAppDbContext
{
    DbSet<User> Users { get; }
    DbSet<Driver> Drivers { get; }
    DbSet<Vehicle> Vehicles { get; }
    DbSet<Route> Routes { get; }
    DbSet<Shipment> Shipments { get; }
    DbSet<ShipmentEvent> ShipmentEvents { get; }
    DbSet<DeliveryEvidence> DeliveryEvidences { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

public interface IPricingService
{
    decimal CalculateCost(double distanceKm, decimal weightKg, ShipmentPriority priority);
}

public interface INotificationService
{
    Task NotifyAsync(string eventType, Guid recipientUserId, string payload, CancellationToken ct = default);
}

public interface IDeliveryValidator
{
    Task<DeliveryValidationResponse> ValidateAsync(Stream guideImage, CancellationToken ct = default);
}
public record DeliveryValidationResponse(string? ReceiverName, string? ReceiverIdNumber,
    DateTime? ReceptionDate, string? GuideNumber, ValidationResult Result);

public interface IJwtTokenGenerator
{
    string Generate(Guid userId, string email, UserRole role);
}
