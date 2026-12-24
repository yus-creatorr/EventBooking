using System.ComponentModel.DataAnnotations;

namespace EventBooking.Application;

public class CreateOrderDto
{
    public int AttendeeId { get; set; }
    [Required, MinLength(1)] public List<OrderItemDto> Items { get; set; } = new();
}
