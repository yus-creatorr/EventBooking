namespace EventBooking.Application;

public record AttendeeDto(int Id, string FullName, string Email, DateTime RegisteredAt);
