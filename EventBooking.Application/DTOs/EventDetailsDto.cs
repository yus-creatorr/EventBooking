using EventBooking.Domain;

namespace EventBooking.Application;

public record EventDetailsDto(int Id, string Title, string? Description, DateTime StartDate, DateTime EndDate,
    EventStatus Status, DateTime CreatedAt, DateTime? UpdatedAt, VenueDto Venue, string OrganizerName,
    List<CategoryDto> Categories, List<TicketTypeDto> TicketTypes, double AverageRating, int ReviewsCount);
