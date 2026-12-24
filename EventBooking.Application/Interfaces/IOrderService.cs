namespace EventBooking.Application;

public interface IOrderService
{
    Task<OrderDto> Create(CreateOrderDto dto);
    Task<OrderDto> GetById(int id);
    Task<OrderDto> Pay(int id);
    Task<OrderDto> Cancel(int id);
    Task ExpireOld();
}
