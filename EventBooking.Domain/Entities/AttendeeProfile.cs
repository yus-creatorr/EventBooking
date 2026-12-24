namespace EventBooking.Domain;

public class AttendeeProfile
{
    public int Id { get; set; }
    public int AttendeeId { get; set; }
    public Attendee Attendee { get; set; } = null!;
    public string? Phone { get; set; }
    public string? City { get; set; }
    public DateTime? BirthDate { get; set; }
}
