using EventBooking.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventBooking.Infrastructure.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasOne(o => o.Attendee).WithMany(a => a.Orders)
            .HasForeignKey(o => o.AttendeeId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(o => o.TotalAmount).HasPrecision(12, 2);
        builder.Property(o => o.Status).HasConversion<string>();
    }
}
