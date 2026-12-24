using EventBooking.Application;

namespace EventBooking.Api;

public class OrderExpiryService(IServiceScopeFactory factory, ILogger<OrderExpiryService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            try
            {
                using var scope = factory.CreateScope();
                await scope.ServiceProvider.GetRequiredService<IOrderService>().ExpireOld();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка проверки заказов");
            }
            await Task.Delay(TimeSpan.FromMinutes(1), token);
        }
    }
}
