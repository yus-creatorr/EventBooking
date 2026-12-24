using System.ComponentModel.DataAnnotations;

namespace EventBooking.Domain;

public class Category
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string Name { get; set; } = "";
    public List<Event> Events { get; set; } = new();
}
