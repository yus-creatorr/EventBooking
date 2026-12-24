namespace EventBooking.Application;

public record TicketDto(Guid Code, string EventTitle, string TicketTypeName, decimal Price, bool IsCheckedIn);
