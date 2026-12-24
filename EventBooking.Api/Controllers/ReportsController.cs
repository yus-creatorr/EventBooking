using EventBooking.Application;
using EventBooking.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventBooking.Api.Controllers;

[ApiController]
[Route("reports")]
public class ReportsController(IAppDbContext db) : ControllerBase
{
    [HttpGet("events/{id}/sales")]
    public async Task<IActionResult> GetSales(int id)
    {
        var data = await db.TicketTypes.AsNoTracking()
            .Where(t => t.EventId == id)
            .Select(t => new
            {
                t.Name,
                t.Quantity,
                Sold = t.Tickets.Count(x => x.Order.Status == OrderStatus.Paid),
                Revenue = t.Tickets.Where(x => x.Order.Status == OrderStatus.Paid).Sum(x => x.Price),
                CheckedIn = t.Tickets.Count(x => x.Order.Status == OrderStatus.Paid && x.IsCheckedIn)
            })
            .ToListAsync();

        return Ok(data.Select(t => new TicketSalesDto(t.Name, t.Sold, t.Revenue,
            t.Quantity == 0 ? 0 : t.Sold * 100.0 / t.Quantity,
            t.Sold == 0 ? 0 : t.CheckedIn * 100.0 / t.Sold)));
    }

    [HttpGet("top-events")]
    public async Task<IActionResult> GetTopEvents(int count = 5) =>
        Ok(await db.Tickets.AsNoTracking()
            .Where(t => t.Order.Status == OrderStatus.Paid)
            .GroupBy(t => new { t.TicketType.EventId, t.TicketType.Event.Title })
            .OrderByDescending(g => g.Sum(t => t.Price))
            .Take(count)
            .Select(g => new TopEventDto(g.Key.EventId, g.Key.Title, g.Sum(t => t.Price)))
            .ToListAsync());
}
