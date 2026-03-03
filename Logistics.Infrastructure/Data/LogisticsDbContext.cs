using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logistics.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Infrastructure.Data
{  
    public class LogisticsDbContext : DbContext
    {
        public LogisticsDbContext(DbContextOptions<LogisticsDbContext> options) : base(options) { }

        public DbSet<Client> Clients => Set<Client>();
        public DbSet<Vehicle> Vehicles => Set<Vehicle>();
        public DbSet<Driver> Drivers => Set<Driver>();
        public DbSet<Shipment> Shipments => Set<Shipment>();
        public DbSet<ShipmentStatusHistory> ShipmentStatusHistories => Set<ShipmentStatusHistory>();
        public DbSet<Logistics.Domain.Entities.User> Users => Set<Logistics.Domain.Entities.User>();
        public DbSet<Invoice> Invoices => Set<Invoice>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<Vehicle>().HasIndex(v => v.RegistrationNumber).IsUnique();
            mb.Entity<Shipment>()
                .HasOne(s => s.Client).WithMany(c => c.Shipments).HasForeignKey(s => s.ClientId);
            mb.Entity<Shipment>()
                .HasOne(s => s.Vehicle).WithMany(v => v.Shipments).HasForeignKey(s => s.VehicleId);
            mb.Entity<ShipmentStatusHistory>()
                .HasOne(h => h.Shipment).WithMany(s => s.StatusHistory).HasForeignKey(h => h.ShipmentId);
            mb.Entity<Invoice>()
                .HasOne(i => i.Shipment).WithOne(s => s.Invoice).HasForeignKey<Invoice>(i => i.ShipmentId);
        }
    }
}
