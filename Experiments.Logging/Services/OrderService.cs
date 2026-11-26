using Serilog;

namespace Experiments.Logging.Services;

public class OrderService
{
    private readonly ILogger<OrderService> _logger;

    public OrderService(ILogger<OrderService> logger)
    {
        _logger = logger;
    }

    public void ProcessOrder(int orderId, string customerName)
    {
        _logger.LogInformation("ProcessOrder => Processing order {OrderId} for customer {CustomerName}",
            orderId, customerName);

        try
        {
            _logger.LogDebug("ProcessOrder => Validating order items");

            if (orderId > 1000)
            {
                _logger.LogWarning("ProcessOrder => Large order ID detected: {OrderId}", orderId);
            }

            _logger.LogInformation("ProcessOrder => Order {OrderId} processed successfully", orderId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ProcessOrder => Failed to process order {OrderId}", orderId);
            throw;
        }
    }

    public void CancelOrder(int orderId, string reason)
    {
        Log.Warning("CancelOrder => Cancelling order {OrderId}. Reason: {CancellationReason}",
            orderId, reason);

        Log.Information("CancelOrder => Order {OrderId} cancelled successfully", orderId);
    }
}
