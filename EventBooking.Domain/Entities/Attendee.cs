using System.ComponentModel.DataAnnotations;

namespace EventBooking.Domain;

public class Attendee
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string FullName { get; set; } = "";
    [Required, MaxLength(150)] public string Email { get; set; } = "";
    public DateTime RegisteredAt { get; set; }
    public AttendeeProfile? Profile { get; set; }
    public List<Ticket> Tickets { get; set; } = new();
    public List<Order> Orders { get; set; } = new();
}
