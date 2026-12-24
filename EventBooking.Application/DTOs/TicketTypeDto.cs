namespace EventBooking.Application;

public record TicketTypeDto(int Id, string Name, decimal Price, int Quantity, int Available);
