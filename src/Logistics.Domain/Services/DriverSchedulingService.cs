using Logistics.Domain.Entities;
using Logistics.Domain.Exceptions;

namespace Logistics.Domain.Services;

// La regla estrella, idéntica en las tres versiones: la lógica de negocio
// no depende del estilo arquitectónico. Servicio puro y testeable.
public class DriverSchedulingService
{
    public void EnsureNoOverlap(IEnumerable<Shipment> active, DateTime start, DateTime end)
    {
        if (end <= start)
            throw new DomainException("La ventana horaria es inválida.");
        foreach (var s in active)
            if (start < s.ScheduledEndUtc && s.ScheduledStartUtc < end)
                throw new DomainException($"Solapamiento con el envío {s.TrackingNumber}.");
    }
}
