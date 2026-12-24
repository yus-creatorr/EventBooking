using EventBooking.Application;
using EventBooking.Application.Services;
using EventBooking.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventBooking.Api.Controllers;

[ApiController]
[Route("events")]
public class EventsController(IEventService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(string? city, int? categoryId, DateTime? dateFrom, DateTime? dateTo,
        decimal? maxPrice, string? search, string sortBy = "date", string sortDir = "asc",
        int page = 1, int pageSize = 10) =>
        Ok(await service.GetAll(city, categoryId, dateFrom, dateTo, maxPrice, search, sortBy, sortDir, page, pageSize));

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id) => Ok(await service.GetById(id));

    [HttpPost]
    public async Task<IActionResult> Create(EventCreateDto dto) => Ok(new { id = await service.Create(dto) });

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, EventUpdateDto dto)
    {
        await service.Update(id, dto);
        return NoContent();
    }

    [HttpPost("{id}/publish")]
    public async Task<IActionResult> Publish(int id)
    {
        await service.Publish(id);
        return Ok();
    }

    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        await service.Cancel(id);
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await service.Delete(id);
        return NoContent();
    }

    [HttpPost("{id}/ticket-types")]
    public async Task<IActionResult> AddTicketType(int id, TicketTypeCreateDto dto) =>
        Ok(await service.AddTicketType(id, dto));

    [HttpGet("{id}/reviews")]
    public async Task<IActionResult> GetReviews(int id, int page = 1, int pageSize = 10) =>
        Ok(await service.GetReviews(id, page, pageSize));

    [HttpPost("{id}/reviews")]
    public async Task<IActionResult> AddReview(int id, ReviewCreateDto dto) => Ok(await service.AddReview(id, dto));
}
