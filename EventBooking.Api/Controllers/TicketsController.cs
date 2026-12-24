using EventBooking.Application;
using EventBooking.Application.Services;
using EventBooking.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventBooking.Api.Controllers;

[ApiController]
[Route("tickets")]
public class TicketsController(IAppDbContext db) : ControllerBase
{
    [HttpGet("{code}")]
    public async Task<IActionResult> Get(Guid code)
    {
        var ticket = await Find(code);
        return ticket == null ? NotFound() : Ok(ticket.ToDto());
    }

    [HttpPost("{code}/check-in")]
    public async Task<IActionResult> CheckIn(Guid code)
    {
        var ticket = await Find(code);
        if (ticket == null) return NotFound();
        if (ticket.Order.Status != OrderStatus.Paid) return BadRequest("Билет не оплачен");
        if (ticket.IsCheckedIn) return BadRequest("Уже прошёл check-in");
        if (DateTime.UtcNow < ticket.TicketType.Event.StartDate.AddHours(-2))
            return BadRequest("Ещё слишком рано");

        ticket.IsCheckedIn = true;
        ticket.CheckedInAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Ok(ticket.ToDto());
    }

    private Task<Ticket?> Find(Guid code) =>
        db.Tickets.Include(t => t.Order).Include(t => t.TicketType).ThenInclude(t => t.Event)
            .FirstOrDefaultAsync(t => t.Code == code);
}
