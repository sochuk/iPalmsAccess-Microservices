using Microsoft.EntityFrameworkCore;
using iPalmsAccess.AuthService.Models;

namespace iPalmsAccess.AuthService.Data
{
    public class AuthDbContext : DbContext
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
        {
        }

        public DbSet<iPalmsAccess.AuthService.Models.MessageQueue>? MessageQueue { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure MessageQueue entity
            modelBuilder.Entity<iPalmsAccess.AuthService.Models.MessageQueue>(entity =>
            {
                entity.ToTable("MessageQueue");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.MessageType).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Payload).IsRequired();
                entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Pending");
                entity.Property(e => e.Priority).HasDefaultValue(0);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.ProcessedAt);
                entity.Property(e => e.RetryCount).HasDefaultValue(0);
                entity.Property(e => e.MaxRetries).HasDefaultValue(3);
                entity.Property(e => e.ErrorMessage);
                entity.Property(e => e.CorrelationId).HasMaxLength(100);
                entity.Property(e => e.Source).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Destination).HasMaxLength(100);
                entity.Property(e => e.ExpiresAt);
                entity.Property(e => e.Headers);

                entity.HasIndex(e => new { e.Status, e.Priority });
                entity.HasIndex(e => e.CreatedAt);
                entity.HasIndex(e => e.CorrelationId);
            });
        }

        public DateTime GetServerTime()
        {
            return DateTime.Now;
        }
    }
}