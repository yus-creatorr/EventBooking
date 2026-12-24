using EventBooking.Domain;

namespace EventBooking.Application;

public static class Mapping
{
    public static VenueDto ToDto(this Venue v) => new(v.Id, v.Name, v.Address, v.City, v.Capacity);

    public static OrganizerDto ToDto(this Organizer o) => new(o.Id, o.CompanyName, o.ContactEmail, o.Phone);

    public static AttendeeDto ToDto(this Attendee a) => new(a.Id, a.FullName, a.Email, a.RegisteredAt);

    public static TicketTypeDto ToDto(this TicketType t) =>
        new(t.Id, t.Name, t.Price, t.Quantity, t.Quantity - t.SoldCount);

    public static ReviewDto ToDto(this Review r) => new(r.Id, r.AttendeeId, r.Rating, r.Comment, r.CreatedAt);

    public static TicketDto ToDto(this Ticket t) =>
        new(t.Code, t.TicketType.Event.Title, t.TicketType.Name, t.Price, t.IsCheckedIn);

    public static OrderDto ToDto(this Order o) =>
        new(o.Id, o.Status, o.TotalAmount, o.CreatedAt, o.Tickets.Select(t => t.ToDto()).ToList());
}
