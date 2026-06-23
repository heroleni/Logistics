using Logistics.Application.Abstractions;
using Logistics.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Infrastructure.Persistence;

public class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> o) : base(o) { }
    public DbSet<User> Users => Set<User>();
    public DbSet<Driver> Drivers => Set<Driver>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Route> Routes => Set<Route>();
    public DbSet<Shipment> Shipments => Set<Shipment>();
    public DbSet<ShipmentEvent> ShipmentEvents => Set<ShipmentEvent>();
    public DbSet<DeliveryEvidence> DeliveryEvidences => Set<DeliveryEvidence>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>().HasIndex(u => u.Email).IsUnique();
        b.Entity<Shipment>().HasIndex(s => s.TrackingNumber).IsUnique();
        b.Entity<Shipment>().HasMany(s => s.Events).WithOne().HasForeignKey(e => e.ShipmentId);
        b.Entity<Driver>().HasOne(d => d.User).WithMany().HasForeignKey(d => d.UserId);
    }
}

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Users.Any()) return;
        string H(string p) => BCrypt.Net.BCrypt.HashPassword(p);
        var cli = new User { FullName = "Cliente Demo", Email = "cliente@demo.com", PasswordHash = H("Demo123!"), Role = Domain.Enums.UserRole.Client };
        var ope = new User { FullName = "Operador Demo", Email = "operador@demo.com", PasswordHash = H("Demo123!"), Role = Domain.Enums.UserRole.Operator };
        var con = new User { FullName = "Conductor Demo", Email = "conductor@demo.com", PasswordHash = H("Demo123!"), Role = Domain.Enums.UserRole.Driver };
        var adm = new User { FullName = "Admin Demo", Email = "admin@demo.com", PasswordHash = H("Demo123!"), Role = Domain.Enums.UserRole.Admin };
        db.Users.AddRange(cli, ope, con, adm);
        db.Drivers.Add(new Driver { UserId = con.Id, LicenseNumber = "LIC-001" });
        db.Vehicles.Add(new Vehicle { Plate = "ABC-123", MaxLoadKg = 1000 });
        db.SaveChanges();
    }
}
