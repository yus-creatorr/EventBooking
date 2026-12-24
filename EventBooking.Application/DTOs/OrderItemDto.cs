using System.ComponentModel.DataAnnotations;

namespace EventBooking.Application;

public class OrderItemDto
{
    public int TicketTypeId { get; set; }
    [Range(1, 5)] public int Quantity { get; set; }
}
