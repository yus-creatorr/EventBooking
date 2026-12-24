using System.ComponentModel.DataAnnotations;

namespace EventBooking.Application;

public class ReviewCreateDto
{
    public int AttendeeId { get; set; }
    [Range(1, 5)] public int Rating { get; set; }
    [MaxLength(1000)] public string? Comment { get; set; }
}
