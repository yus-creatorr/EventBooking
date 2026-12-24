using System.ComponentModel.DataAnnotations;

namespace EventBooking.Domain;

public class TicketType
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public Event Event { get; set; } = null!;
    [Required, MaxLength(100)] public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int SoldCount { get; set; }
    public List<Ticket> Tickets { get; set; } = new();
}
