using EventBooking.Application;
using EventBooking.Application.Services;
using EventBooking.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventBooking.Api.Controllers;

[ApiController]
[Route("attendees")]
public class AttendeesController(IAppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(int page = 1, int pageSize = 10)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var total = await db.Attendees.CountAsync();
        var items = await db.Attendees.AsNoTracking().OrderBy(a => a.Id)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return Ok(new PagedResult<AttendeeDto>(items.Select(a => a.ToDto()).ToList(), page, pageSize, total));
    }

    [HttpPost]
    public async Task<IActionResult> Create(AttendeeCreateDto dto)
    {
        if (await db.Attendees.AnyAsync(a => a.Email == dto.Email))
            return Conflict("Email уже занят");

        var attendee = new Attendee { FullName = dto.FullName, Email = dto.Email };
        db.Attendees.Add(attendee);
        await db.SaveChangesAsync();
        return Ok(attendee.ToDto());
    }

    [HttpPut("{id}/profile")]
    public async Task<IActionResult> SaveProfile(int id, AttendeeProfileDto dto)
    {
        var attendee = await db.Attendees.Include(a => a.Profile).FirstOrDefaultAsync(a => a.Id == id);
        if (attendee == null) return NotFound();

        attendee.Profile ??= new AttendeeProfile();
        attendee.Profile.Phone = dto.Phone;
        attendee.Profile.City = dto.City;
        attendee.Profile.BirthDate = dto.BirthDate == null
            ? null
            : DateTime.SpecifyKind(dto.BirthDate.Value, DateTimeKind.Utc);
        await db.SaveChangesAsync();
        return Ok(dto);
    }

    [HttpGet("{id}/tickets")]
    public async Task<IActionResult> GetTickets(int id) =>
        Ok(await db.Tickets.AsNoTracking().Where(t => t.AttendeeId == id)
            .Select(t => new TicketDto(t.Code, t.TicketType.Event.Title, t.TicketType.Name, t.Price, t.IsCheckedIn))
            .ToListAsync());

    [HttpGet("{id}/orders")]
    public async Task<IActionResult> GetOrders(int id, int page = 1, int pageSize = 10)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var query = db.Orders.AsNoTracking().IgnoreQueryFilters().Where(o => o.AttendeeId == id);
        var total = await query.CountAsync();
        var orders = await query
            .Include(o => o.Tickets).ThenInclude(t => t.TicketType).ThenInclude(t => t.Event)
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return Ok(new PagedResult<OrderDto>(orders.Select(o => o.ToDto()).ToList(), page, pageSize, total));
    }
}
