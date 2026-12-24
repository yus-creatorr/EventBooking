using EventBooking.Domain;

namespace EventBooking.Application;

public record EventDto(int Id, string Title, DateTime StartDate, string City, EventStatus Status, decimal? MinPrice);
