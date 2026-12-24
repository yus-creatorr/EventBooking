using EventBooking.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventBooking.Infrastructure.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasIndex(c => c.Name).IsUnique();
        builder.HasData(
            new Category { Id = 1, Name = "Концерт" },
            new Category { Id = 2, Name = "Конференция" },
            new Category { Id = 3, Name = "Спорт" },
            new Category { Id = 4, Name = "Театр" },
            new Category { Id = 5, Name = "Выставка" });
    }
}
