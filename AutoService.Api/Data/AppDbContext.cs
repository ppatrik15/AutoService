using AutoService.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Api.Data;

public class AppDbContext:DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Work> Works => Set<Work>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Id).ValueGeneratedOnAdd();

            entity.Property(c => c.Name).IsRequired().HasMaxLength(200);
            entity.Property(c => c.Address).IsRequired().HasMaxLength(300);
            entity.Property(c => c.Email).IsRequired().HasMaxLength(200);
        });

        modelBuilder.Entity<Work>(entity =>
        {
            entity.HasKey(w => w.Id);
            entity.Property(w => w.Id).ValueGeneratedOnAdd();

            entity.Property(w => w.LicensePlate).IsRequired().HasMaxLength(7);
            entity.Property(w => w.Description).IsRequired().HasMaxLength(1000);
            entity.Property(w => w.RepairLog).IsRequired(false).HasMaxLength(2000);

            // 1:N kapcsolat: egy ügyfélhez több munka tartozhat
            entity.HasOne(w => w.Customer)
                .WithMany(c => c.Works)
                .HasForeignKey(w => w.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}