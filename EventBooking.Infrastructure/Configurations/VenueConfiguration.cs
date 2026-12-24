using EventBooking.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventBooking.Infrastructure.Configurations;

public class VenueConfiguration : IEntityTypeConfiguration<Venue>
{
    public void Configure(EntityTypeBuilder<Venue> builder)
    {
        builder.HasData(
            new Venue { Id = 1, Name = "Кохи Борбад", Address = "пр. Исмоили Сомони 26", City = "Душанбе", Capacity = 2000 },
            new Venue { Id = 2, Name = "Арбоб", Address = "ул. Ленина 1", City = "Худжанд", Capacity = 800 });
    }
}
