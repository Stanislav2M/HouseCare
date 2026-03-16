using Microsoft.EntityFrameworkCore;
using MaintenanceManagement.Models;

namespace MaintenanceManagement.Data;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Property> Properties { get; set; }
    public DbSet<MaintenanceCategory> MaintenanceCategories { get; set; }
    public DbSet<MaintenanceRequest> MaintenanceRequests { get; set; }
    public DbSet<MaintenanceLog> MaintenanceLogs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=maintenance.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure User entity
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Role).HasConversion<string>();
            entity.HasOne(e => e.Property)
                  .WithMany()
                  .HasForeignKey(e => e.PropertyId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // Configure Property entity
        modelBuilder.Entity<Property>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        // Configure MaintenanceCategory entity
        modelBuilder.Entity<MaintenanceCategory>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        // Configure MaintenanceRequest entity
        modelBuilder.Entity<MaintenanceRequest>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Priority).HasConversion<string>();
            entity.Property(e => e.Status).HasConversion<string>();

            entity.HasOne(e => e.Category)
                  .WithMany()
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Resident)
                  .WithMany()
                  .HasForeignKey(e => e.ResidentId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.AssignedWorker)
                  .WithMany()
                  .HasForeignKey(e => e.AssignedWorkerId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Property)
                  .WithMany()
                  .HasForeignKey(e => e.PropertyId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.Logs)
                  .WithOne(l => l.Request)
                  .HasForeignKey(l => l.RequestId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure MaintenanceLog entity
        modelBuilder.Entity<MaintenanceLog>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.User)
                  .WithMany()
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
