using Logistics.Domain.Enums;

namespace Logistics.Domain.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }
}

public class User : BaseEntity
{
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;
}

public class Driver : BaseEntity
{
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public string LicenseNumber { get; set; } = "";
    public bool IsAvailable { get; set; } = true;
}

public class Vehicle : BaseEntity
{
    public string Plate { get; set; } = "";
    public decimal MaxLoadKg { get; set; }
    public bool IsActive { get; set; } = true;
}

public class Route : BaseEntity
{
    public string Origin { get; set; } = "";
    public string Destination { get; set; } = "";
    public double EstimatedDistanceKm { get; set; }
    public int EstimatedMinutes { get; set; }
}

public class Shipment : BaseEntity
{
    public string TrackingNumber { get; set; } = "";
    public Guid ClientId { get; set; }
    public User? Client { get; set; }
    public Guid? DriverId { get; set; }
    public Driver? Driver { get; set; }
    public Guid? VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }
    public Guid? RouteId { get; set; }
    public Route? Route { get; set; }

    public string PickupPoint { get; set; } = "";
    public string DeliveryPoint { get; set; } = "";
    public string GoodsType { get; set; } = "";
    public decimal WeightKg { get; set; }
    public string? Notes { get; set; }

    public ShipmentStatus Status { get; set; } = ShipmentStatus.Created;
    public ShipmentPriority Priority { get; set; } = ShipmentPriority.Normal;
    public DateTime ScheduledStartUtc { get; set; }
    public DateTime ScheduledEndUtc { get; set; }
    public decimal Cost { get; set; }

    public ICollection<ShipmentEvent> Events { get; set; } = new List<ShipmentEvent>();
}

public class ShipmentEvent : BaseEntity
{
    public Guid ShipmentId { get; set; }
    public string EventType { get; set; } = "";
    public string Description { get; set; } = "";
    public Guid? ActorUserId { get; set; }
}

public class DeliveryEvidence : BaseEntity
{
    public Guid ShipmentId { get; set; }
    public string EncryptedFilePath { get; set; } = "";
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public Guid ResponsibleUserId { get; set; }
    public string? ReceiverName { get; set; }
    public string? ReceiverIdNumber { get; set; }
    public DateTime? ReceptionDate { get; set; }
    public string? GuideNumber { get; set; }
    public ValidationResult? AiResult { get; set; }
}
