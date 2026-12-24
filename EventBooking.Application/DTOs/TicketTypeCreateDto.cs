using System.ComponentModel.DataAnnotations;

namespace EventBooking.Application;

public class TicketTypeCreateDto
{
    [Required, MaxLength(100)] public string Name { get; set; } = "";
    [Range(0, 1000000)] public decimal Price { get; set; }
    [Range(0, 1000000)] public int Quantity { get; set; }
}
