namespace EventBooking.Application;

public interface IEventService
{
    Task<PagedResult<EventDto>> GetAll(string? city, int? categoryId, DateTime? dateFrom,
        DateTime? dateTo, decimal? maxPrice, string? search, string sortBy, string sortDir, int page, int pageSize);
    Task<EventDetailsDto> GetById(int id);
    Task<int> Create(EventCreateDto dto);
    Task Update(int id, EventUpdateDto dto);
    Task Publish(int id);
    Task Cancel(int id);
    Task Delete(int id);
    Task<TicketTypeDto> AddTicketType(int id, TicketTypeCreateDto dto);
    Task<PagedResult<ReviewDto>> GetReviews(int id, int page, int pageSize);
    Task<ReviewDto> AddReview(int id, ReviewCreateDto dto);
}
