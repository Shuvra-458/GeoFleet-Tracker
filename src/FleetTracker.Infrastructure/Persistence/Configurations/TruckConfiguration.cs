using FleetTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FleetTracker.Infrastructure.Persistence.Configurations;

public class TruckConfiguration : IEntityTypeConfiguration<Truck>
{
    public void Configure(EntityTypeBuilder<Truck> builder)
    {
        builder.ToTable("trucks");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Vin).HasMaxLength(17).IsRequired();
        builder.Property(t => t.LicensePlate).HasMaxLength(20).IsRequired();
        builder.Property(t => t.Model).HasMaxLength(100);
        builder.Property(t => t.CapacityKg).IsRequired();

        // Store Enum as string in DB
        builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(20).IsRequired();

        // Add PostGIS mapping
        builder.Property(t => t.CurrentLocation).HasColumnType("geometry (Point)");
    }
}