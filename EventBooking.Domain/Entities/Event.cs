using System.ComponentModel.DataAnnotations;

namespace EventBooking.Domain;

public class Event
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string Title { get; set; } = "";
    [MaxLength(2000)] public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public EventStatus Status { get; set; }
    public int VenueId { get; set; }
    public Venue Venue { get; set; } = null!;
    public int OrganizerId { get; set; }
    public Organizer Organizer { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    public List<Category> Categories { get; set; } = new();
    public List<TicketType> TicketTypes { get; set; } = new();
    public List<Review> Reviews { get; set; } = new();
}
