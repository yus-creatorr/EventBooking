using EventBooking.Application;
using EventBooking.Application.Services;
using EventBooking.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventBooking.Api.Controllers;

[ApiController]
[Route("venues")]
public class VenuesController(IAppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok((await db.Venues.AsNoTracking().ToListAsync()).Select(v => v.ToDto()));

    [HttpPost]
    public async Task<IActionResult> Create(VenueCreateDto dto)
    {
        var venue = new Venue { Name = dto.Name, Address = dto.Address, City = dto.City, Capacity = dto.Capacity };
        db.Venues.Add(venue);
        await db.SaveChangesAsync();
        return Ok(venue.ToDto());
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var venue = await db.Venues.FindAsync(id);
        if (venue == null) return NotFound();
        if (await db.Events.IgnoreQueryFilters().AnyAsync(e => e.VenueId == id))
            return Conflict("У площадки есть события");

        db.Venues.Remove(venue);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
