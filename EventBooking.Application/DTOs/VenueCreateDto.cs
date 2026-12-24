using System.ComponentModel.DataAnnotations;

namespace EventBooking.Application;

public class VenueCreateDto
{
    [Required, MaxLength(100)] public string Name { get; set; } = "";
    [Required] public string Address { get; set; } = "";
    [Required] public string City { get; set; } = "";
    [Range(1, 1000000)] public int Capacity { get; set; }
}
