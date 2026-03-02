using Devices.Domain.Devices;
using Microsoft.EntityFrameworkCore;

namespace Devices.Infrastructure.Persistence;

public sealed class DevicesDbContext : DbContext
{
    public DevicesDbContext(DbContextOptions<DevicesDbContext> options) : base(options) { }

    public DbSet<Device> Devices => Set<Device>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var device = modelBuilder.Entity<Device>();

        device.ToTable("devices");
        device.HasKey(x => x.Id);

        device.Property(x => x.Id).HasColumnName("id");

        device.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(200)
            .IsRequired();

        device.Property(x => x.Brand)
            .HasColumnName("brand")
            .HasMaxLength(200)
            .IsRequired();

        device.Property(x => x.State)
            .HasColumnName("state")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        device.Property(x => x.CreationTime)
            .HasColumnName("creation_time")
            .IsRequired();

        device.HasIndex(x => x.Brand).HasDatabaseName("ix_devices_brand");
        device.HasIndex(x => x.State).HasDatabaseName("ix_devices_state");
    }
}