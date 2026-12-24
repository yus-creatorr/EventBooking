using System.Data;
using EventBooking.Domain;
using Microsoft.EntityFrameworkCore;

namespace EventBooking.Application.Services;

public class OrderService(IAppDbContext db) : IOrderService
{
    public async Task<OrderDto> Create(CreateOrderDto dto)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        if (!await db.Attendees.AnyAsync(a => a.Id == dto.AttendeeId))
            throw new AppException(404, "Участник не найден");

        var order = new Order { AttendeeId = dto.AttendeeId, Status = OrderStatus.Pending };
        var newTickets = new Dictionary<int, int>();

        foreach (var item in dto.Items)
        {
            var type = await db.TicketTypes.Include(t => t.Event)
                .FirstOrDefaultAsync(t => t.Id == item.TicketTypeId)
                ?? throw new AppException(404, "Тип билета не найден");

            if (type.Event == null || type.Event.Status != EventStatus.Published || type.Event.StartDate <= DateTime.UtcNow)
                throw new AppException(400, "Продажа на это событие закрыта");
            if (item.Quantity > type.Quantity - type.SoldCount)
                throw new AppException(400, "Недостаточно билетов");

            var bought = await db.Tickets.CountAsync(t => t.AttendeeId == dto.AttendeeId
                && t.TicketType.EventId == type.EventId
                && (t.Order.Status == OrderStatus.Pending || t.Order.Status == OrderStatus.Paid));
            var now = newTickets.GetValueOrDefault(type.EventId) + item.Quantity;
            if (bought + now > 5)
                throw new AppException(400, "Не более 5 билетов на одно событие");
            newTickets[type.EventId] = now;

            type.SoldCount += item.Quantity;
            for (var i = 0; i < item.Quantity; i++)
            {
                order.Tickets.Add(new Ticket
                {
                    TicketType = type,
                    AttendeeId = dto.AttendeeId,
                    Code = Guid.NewGuid(),
                    Price = type.Price
                });
                order.TotalAmount += type.Price;
            }
        }

        db.Orders.Add(order);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return order.ToDto();
    }

    public async Task<OrderDto> GetById(int id) => (await Find(id)).ToDto();

    public async Task<OrderDto> Pay(int id)
    {
        var order = await Find(id);
        if (order.Status != OrderStatus.Pending || order.CreatedAt < DateTime.UtcNow.AddMinutes(-15))
            throw new AppException(400, "Заказ нельзя оплатить");

        order.Status = OrderStatus.Paid;
        order.PaidAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return order.ToDto();
    }

    public async Task<OrderDto> Cancel(int id)
    {
        var order = await Find(id);
        if (order.Status != OrderStatus.Pending && order.Status != OrderStatus.Paid)
            throw new AppException(400, "Заказ нельзя отменить");

        Release(order, OrderStatus.Cancelled);
        await db.SaveChangesAsync();
        return order.ToDto();
    }

    public async Task ExpireOld()
    {
        var limit = DateTime.UtcNow.AddMinutes(-15);
        var orders = await db.Orders
            .Include(o => o.Tickets).ThenInclude(t => t.TicketType)
            .Where(o => o.Status == OrderStatus.Pending && o.CreatedAt < limit)
            .ToListAsync();

        foreach (var order in orders)
            Release(order, OrderStatus.Expired);

        await db.SaveChangesAsync();
    }

    private static void Release(Order order, OrderStatus status)
    {
        order.Status = status;
        foreach (var ticket in order.Tickets)
            ticket.TicketType.SoldCount--;
    }

    private async Task<Order> Find(int id) =>
        await db.Orders
            .Include(o => o.Tickets).ThenInclude(t => t.TicketType).ThenInclude(t => t.Event)
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(o => o.Id == id) ?? throw new AppException(404, "Заказ не найден");
}
