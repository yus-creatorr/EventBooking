using System.ComponentModel.DataAnnotations;

namespace EventBooking.Application;

public class AttendeeCreateDto
{
    [Required, MaxLength(100)] public string FullName { get; set; } = "";
    [Required, EmailAddress, MaxLength(150)] public string Email { get; set; } = "";
}
