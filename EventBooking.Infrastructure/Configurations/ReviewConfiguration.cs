using EventBooking.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventBooking.Infrastructure.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.HasOne(r => r.Event).WithMany(e => e.Reviews).HasForeignKey(r => r.EventId);
        builder.HasOne(r => r.Attendee).WithMany().HasForeignKey(r => r.AttendeeId);
        builder.HasIndex(r => new { r.EventId, r.AttendeeId }).IsUnique();
    }
}
