using EventBooking.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventBooking.Infrastructure.Configurations;

public class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.HasOne(e => e.Venue).WithMany(v => v.Events)
            .HasForeignKey(e => e.VenueId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.Organizer).WithMany(o => o.Events)
            .HasForeignKey(e => e.OrganizerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(e => e.Categories).WithMany(c => c.Events)
            .UsingEntity(j => j.ToTable("EventCategories"));
        builder.Property(e => e.Status).HasConversion<string>();
        builder.HasIndex(e => new { e.Status, e.StartDate });
        builder.HasQueryFilter(e => !e.IsDeleted);
        builder.ToTable(t => t.HasCheckConstraint("CK_Event_Dates", "\"EndDate\" > \"StartDate\""));
    }
}
