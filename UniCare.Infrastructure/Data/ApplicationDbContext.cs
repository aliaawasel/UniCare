using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniCare.Domain.Entities;
namespace UniCare.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // =======================
            // Device → User
            // =======================
            builder.Entity<Device>()
                .HasOne(d => d.Customer)
                .WithMany(u => u.Devices)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.Restrict); // ⬅️ IMPORTANT

            // =======================
            // Address → User
            // =======================
            builder.Entity<CustomerAddress>()
                .HasOne(a => a.Customer)
                .WithMany(u => u.CustomerAddresses)
                .HasForeignKey(a => a.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // =======================
            // Log → User
            // =======================
            builder.Entity<Log>()
                .HasOne(l => l.User)
                .WithMany()
                .HasForeignKey(l => l.ChangedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // =======================
            // MaintenanceRequest → Device
            // =======================
            builder.Entity<MaintenanceRequest>()
                .HasOne(m => m.Device)
                .WithMany(d => d.MaintenanceRequests)
                .HasForeignKey(m => m.DeviceId)
                .OnDelete(DeleteBehavior.Cascade);

            // =======================
            // Images → MaintenanceRequest
            // =======================
            builder.Entity<MaintenanceRequestImage>()
                .HasOne(i => i.MaintenanceRequest)
                .WithMany(m => m.MaintenanceRequestImages)
                .HasForeignKey(i => i.MaintenanceRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            // =======================
            // Log → MaintenanceRequest
            // =======================
            builder.Entity<Log>()
                .HasOne(l => l.MaintenanceRequest)
                .WithMany()
                .HasForeignKey(l => l.MaintenanceRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            // =======================
            // Setting
            // =======================
            builder.Entity<Setting>()
                .HasKey(x => x.Id);

            builder.Entity<MaintenanceRequest>()
                .HasOne(m => m.CustomerAddress)
                .WithMany()
                .HasForeignKey(m => m.CustomerAddressId)
                .OnDelete(DeleteBehavior.NoAction);
        }



        public DbSet<MaintenanceRequest> MaintenanceRequests { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<MaintenanceRequestImage> maintenanceRequestImages { get; set; }
        public DbSet<CustomerAddress> CustomerAddresses { get; set; }
        public DbSet<Log> Logs { get; set; }
        public DbSet<Setting> Settings { get; set; }








    }

}
