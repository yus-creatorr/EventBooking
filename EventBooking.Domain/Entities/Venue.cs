using System.ComponentModel.DataAnnotations;

namespace EventBooking.Domain;

public class Venue
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string Name { get; set; } = "";
    [Required] public string Address { get; set; } = "";
    [Required] public string City { get; set; } = "";
    public int Capacity { get; set; }
    public List<Event> Events { get; set; } = new();
}
