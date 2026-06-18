using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CameraMonitor.Web.Models;

namespace CameraMonitor.Web.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Camera> Cameras { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Capture> Captures { get; set; }
        public DbSet<Recording> Recordings { get; set; }
        public DbSet<SystemConfig> SystemConfigs { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<Event>().HasIndex(e => e.Timestamp);
            builder.Entity<Event>().HasIndex(e => e.EventType);
            builder.Entity<AuditLog>().HasIndex(a => a.Timestamp);
            builder.Entity<Camera>().HasIndex(c => c.IpAddress);
        }
    }
}
