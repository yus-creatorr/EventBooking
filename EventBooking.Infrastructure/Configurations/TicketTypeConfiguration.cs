using EventBooking.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventBooking.Infrastructure.Configurations;

public class TicketTypeConfiguration : IEntityTypeConfiguration<TicketType>
{
    public void Configure(EntityTypeBuilder<TicketType> builder)
    {
        builder.HasOne(t => t.Event).WithMany(e => e.TicketTypes).HasForeignKey(t => t.EventId);
        builder.Property(t => t.Price).HasPrecision(10, 2);
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_TicketType_Quantity", "\"Quantity\" >= 0");
            t.HasCheckConstraint("CK_TicketType_SoldCount", "\"SoldCount\" <= \"Quantity\"");
        });
    }
}
