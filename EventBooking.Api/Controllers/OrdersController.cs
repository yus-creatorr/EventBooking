using EventBooking.Application;
using EventBooking.Application.Services;
using EventBooking.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventBooking.Api.Controllers;

[ApiController]
[Route("orders")]
public class OrdersController(IOrderService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderDto dto) => Ok(await service.Create(dto));

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id) => Ok(await service.GetById(id));

    [HttpPost("{id}/pay")]
    public async Task<IActionResult> Pay(int id) => Ok(await service.Pay(id));

    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> Cancel(int id) => Ok(await service.Cancel(id));
}
