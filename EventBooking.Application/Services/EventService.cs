using EventBooking.Domain;
using Microsoft.EntityFrameworkCore;

namespace EventBooking.Application.Services;

public class EventService(IAppDbContext db) : IEventService
{
    public async Task<PagedResult<EventDto>> GetAll(string? city, int? categoryId, DateTime? dateFrom,
        DateTime? dateTo, decimal? maxPrice, string? search, string sortBy, string sortDir, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.Events.AsNoTracking().Where(e => e.Status == EventStatus.Published);

        if (!string.IsNullOrEmpty(city))
            query = query.Where(e => e.Venue.City == city);
        if (categoryId != null)
            query = query.Where(e => e.Categories.Any(c => c.Id == categoryId));
        if (dateFrom != null)
        {
            var from = Utc(dateFrom.Value);
            query = query.Where(e => e.StartDate >= from);
        }
        if (dateTo != null)
        {
            var to = Utc(dateTo.Value);
            query = query.Where(e => e.StartDate <= to);
        }
        if (maxPrice != null)
            query = query.Where(e => e.TicketTypes.Any(t => t.Price <= maxPrice));
        if (!string.IsNullOrEmpty(search))
            query = query.Where(e => e.Title.ToLower().Contains(search.ToLower()));

        var desc = sortDir == "desc";
        query = sortBy switch
        {
            "title" => desc ? query.OrderByDescending(e => e.Title) : query.OrderBy(e => e.Title),
            "price" => desc
                ? query.OrderByDescending(e => e.TicketTypes.Min(t => (decimal?)t.Price))
                : query.OrderBy(e => e.TicketTypes.Min(t => (decimal?)t.Price)),
            _ => desc ? query.OrderByDescending(e => e.StartDate) : query.OrderBy(e => e.StartDate)
        };

        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize)
            .Select(e => new EventDto(e.Id, e.Title, e.StartDate, e.Venue.City, e.Status,
                e.TicketTypes.Min(t => (decimal?)t.Price)))
            .ToListAsync();

        return new PagedResult<EventDto>(items, page, pageSize, total);
    }

    public async Task<EventDetailsDto> GetById(int id)
    {
        var e = await db.Events.AsNoTracking()
            .Include(x => x.Venue)
            .Include(x => x.Organizer)
            .Include(x => x.Categories)
            .Include(x => x.TicketTypes)
            .Include(x => x.Reviews)
            .FirstOrDefaultAsync(x => x.Id == id) ?? throw new AppException(404, "Событие не найдено");

        return new EventDetailsDto(e.Id, e.Title, e.Description, e.StartDate, e.EndDate, e.Status,
            e.CreatedAt, e.UpdatedAt, e.Venue.ToDto(), e.Organizer.CompanyName,
            e.Categories.Select(c => new CategoryDto(c.Id, c.Name)).ToList(),
            e.TicketTypes.Select(t => t.ToDto()).ToList(),
            e.Reviews.Count == 0 ? 0 : e.Reviews.Average(r => r.Rating), e.Reviews.Count);
    }

    public async Task<int> Create(EventCreateDto dto)
    {
        var e = new Event { Status = EventStatus.Draft };
        await Fill(e, dto);
        db.Events.Add(e);
        await db.SaveChangesAsync();
        return e.Id;
    }

    public async Task Update(int id, EventUpdateDto dto)
    {
        var e = await db.Events.Include(x => x.Categories).FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new AppException(404, "Событие не найдено");
        if (e.Status != EventStatus.Draft)
            throw new AppException(400, "Редактировать можно только Draft");

        await Fill(e, dto);
        await db.SaveChangesAsync();
    }

    public async Task Publish(int id)
    {
        var e = await Find(id);
        if (e.Status != EventStatus.Draft)
            throw new AppException(400, "Опубликовать можно только Draft");
        if (!await db.TicketTypes.AnyAsync(t => t.EventId == id))
            throw new AppException(400, "Нет типов билетов");

        e.Status = EventStatus.Published;
        await db.SaveChangesAsync();
    }

    public async Task Cancel(int id)
    {
        var e = await Find(id);
        e.Status = EventStatus.Cancelled;

        var orders = await db.Orders
            .Where(o => o.Status == OrderStatus.Paid && o.Tickets.Any(t => t.TicketType.EventId == id))
            .ToListAsync();
        foreach (var order in orders)
            order.Status = OrderStatus.Cancelled;

        await db.SaveChangesAsync();
    }

    public async Task Delete(int id)
    {
        var e = await Find(id);
        e.IsDeleted = true;
        await db.SaveChangesAsync();
    }

    public async Task<TicketTypeDto> AddTicketType(int id, TicketTypeCreateDto dto)
    {
        await Find(id);
        var type = new TicketType { EventId = id, Name = dto.Name, Price = dto.Price, Quantity = dto.Quantity };
        db.TicketTypes.Add(type);
        await db.SaveChangesAsync();
        return type.ToDto();
    }

    public async Task<PagedResult<ReviewDto>> GetReviews(int id, int page, int pageSize)
    {
        await Find(id);
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.Reviews.AsNoTracking().Where(r => r.EventId == id);
        var total = await query.CountAsync();
        var items = await query.OrderByDescending(r => r.CreatedAt)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PagedResult<ReviewDto>(items.Select(r => r.ToDto()).ToList(), page, pageSize, total);
    }

    public async Task<ReviewDto> AddReview(int id, ReviewCreateDto dto)
    {
        var e = await Find(id);
        if (e.EndDate > DateTime.UtcNow)
            throw new AppException(400, "Событие ещё не закончилось");

        var visited = await db.Tickets.AnyAsync(t =>
            t.AttendeeId == dto.AttendeeId && t.TicketType.EventId == id && t.IsCheckedIn);
        if (!visited)
            throw new AppException(400, "Участник не был на событии");

        if (await db.Reviews.AnyAsync(r => r.EventId == id && r.AttendeeId == dto.AttendeeId))
            throw new AppException(409, "Отзыв уже есть");

        var review = new Review { EventId = id, AttendeeId = dto.AttendeeId, Rating = dto.Rating, Comment = dto.Comment };
        db.Reviews.Add(review);
        await db.SaveChangesAsync();
        return review.ToDto();
    }

    private async Task Fill(Event e, EventCreateDto dto)
    {
        if (dto.EndDate <= dto.StartDate)
            throw new AppException(400, "EndDate должен быть больше StartDate");
        if (!await db.Venues.AnyAsync(v => v.Id == dto.VenueId))
            throw new AppException(400, "Площадка не найдена");
        if (!await db.Organizers.AnyAsync(o => o.Id == dto.OrganizerId))
            throw new AppException(400, "Организатор не найден");

        e.Title = dto.Title;
        e.Description = dto.Description;
        e.StartDate = Utc(dto.StartDate);
        e.EndDate = Utc(dto.EndDate);
        e.VenueId = dto.VenueId;
        e.OrganizerId = dto.OrganizerId;
        e.Categories = await db.Categories.Where(c => dto.CategoryIds.Contains(c.Id)).ToListAsync();
    }

    private async Task<Event> Find(int id) =>
        await db.Events.FirstOrDefaultAsync(e => e.Id == id) ?? throw new AppException(404, "Событие не найдено");

    private static DateTime Utc(DateTime date) => DateTime.SpecifyKind(date, DateTimeKind.Utc);
}
