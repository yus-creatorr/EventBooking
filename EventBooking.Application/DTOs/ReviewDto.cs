namespace EventBooking.Application;

public record ReviewDto(int Id, int AttendeeId, int Rating, string? Comment, DateTime CreatedAt);
