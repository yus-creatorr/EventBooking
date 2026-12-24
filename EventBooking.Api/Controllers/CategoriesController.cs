using EventBooking.Application;
using EventBooking.Application.Services;
using EventBooking.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventBooking.Api.Controllers;

[ApiController]
[Route("categories")]
public class CategoriesController(IAppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await db.Categories.AsNoTracking().Select(c => new CategoryDto(c.Id, c.Name)).ToListAsync());
}
