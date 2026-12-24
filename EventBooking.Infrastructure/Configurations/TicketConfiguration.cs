using EventBooking.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventBooking.Infrastructure.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.HasOne(t => t.Order).WithMany(o => o.Tickets)
            .HasForeignKey(t => t.OrderId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(t => t.TicketType).WithMany(x => x.Tickets)
            .HasForeignKey(t => t.TicketTypeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(t => t.Attendee).WithMany(a => a.Tickets)
            .HasForeignKey(t => t.AttendeeId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(t => t.Price).HasPrecision(10, 2);
        builder.HasIndex(t => t.Code).IsUnique();
    }
}
