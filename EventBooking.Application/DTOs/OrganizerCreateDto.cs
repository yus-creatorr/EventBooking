using System.ComponentModel.DataAnnotations;

namespace EventBooking.Application;

public class OrganizerCreateDto
{
    [Required, MaxLength(100)] public string CompanyName { get; set; } = "";
    [Required, EmailAddress, MaxLength(150)] public string ContactEmail { get; set; } = "";
    public string? Phone { get; set; }
}
