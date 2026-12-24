using EventBooking.Domain;

namespace EventBooking.Application;

public record OrderDto(int Id, OrderStatus Status, decimal TotalAmount, DateTime CreatedAt, List<TicketDto> Tickets);
