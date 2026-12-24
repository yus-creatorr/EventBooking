using EventBooking.Application;
using EventBooking.Application.Services;
using EventBooking.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventBooking.Api.Controllers;

[ApiController]
[Route("organizers")]
public class OrganizersController(IAppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok((await db.Organizers.AsNoTracking().ToListAsync()).Select(o => o.ToDto()));

    [HttpPost]
    public async Task<IActionResult> Create(OrganizerCreateDto dto)
    {
        var organizer = new Organizer { CompanyName = dto.CompanyName, ContactEmail = dto.ContactEmail, Phone = dto.Phone };
        db.Organizers.Add(organizer);
        await db.SaveChangesAsync();
        return Ok(organizer.ToDto());
    }

    [HttpGet("{id}/events")]
    public async Task<IActionResult> GetEvents(int id) =>
        Ok(await db.Events.AsNoTracking().Where(e => e.OrganizerId == id)
            .Select(e => new EventDto(e.Id, e.Title, e.StartDate, e.Venue.City, e.Status,
                e.TicketTypes.Min(t => (decimal?)t.Price)))
            .ToListAsync());
}
