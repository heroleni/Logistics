using Logistics.Domain.Entities;
using Logistics.Domain.Enums;
using Logistics.Domain.Exceptions;
using Logistics.Domain.Services;
using Xunit;

namespace Logistics.UnitTests;

public class SchedulingTests
{
    private readonly DriverSchedulingService _sut = new();
    private static Shipment S(DateTime a, DateTime b) => new()
        { TrackingNumber = "SHP-T", Status = ShipmentStatus.Assigned, ScheduledStartUtc = a, ScheduledEndUtc = b };

    [Fact]
    public void NoLanza_CuandoNoSeSolapan()
    {
        var ex = Record.Exception(() => _sut.EnsureNoOverlap(
            new[] { S(new(2026,1,1,8,0,0), new(2026,1,1,10,0,0)) },
            new(2026,1,1,10,0,0), new(2026,1,1,12,0,0)));
        Assert.Null(ex);
    }

    [Fact]
    public void Lanza_CuandoSeSolapan()
    {
        Assert.Throws<DomainException>(() => _sut.EnsureNoOverlap(
            new[] { S(new(2026,1,1,8,0,0), new(2026,1,1,10,0,0)) },
            new(2026,1,1,9,0,0), new(2026,1,1,11,0,0)));
    }
}
