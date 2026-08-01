using FleetTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FleetTracker.Infrastructure.Persistence.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");
        builder.HasKey(o => o.Id);

        builder.Property(o => o.Origin).HasMaxLength(255).IsRequired();
        builder.Property(o => o.Destination).HasMaxLength(255).IsRequired();
        builder.Property(o => o.WeightKg).IsRequired();
        builder.Property(o => o.Status).HasConversion<string>().HasMaxLength(20).IsRequired();

        // Relationships
        builder.HasOne<Truck>().WithMany().HasForeignKey(o => o.AssignedTruckId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Driver>().WithMany().HasForeignKey(o => o.AssignedDriverId).OnDelete(DeleteBehavior.Restrict);
    }
}