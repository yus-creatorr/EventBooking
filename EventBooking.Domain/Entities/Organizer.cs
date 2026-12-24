using System.ComponentModel.DataAnnotations;

namespace EventBooking.Domain;

public class Organizer
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string CompanyName { get; set; } = "";
    [Required, MaxLength(150)] public string ContactEmail { get; set; } = "";
    public string? Phone { get; set; }
    public List<Event> Events { get; set; } = new();
}
