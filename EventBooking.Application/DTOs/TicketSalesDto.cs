namespace EventBooking.Application;

public record TicketSalesDto(string TicketType, int Sold, decimal Revenue, double FillPercent, double CheckInPercent);
