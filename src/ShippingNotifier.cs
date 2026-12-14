namespace Sandbox;

/// <summary>
/// Emails the customer when their order leaves the warehouse.
/// </summary>
public class ShippingNotifier
{
    private readonly IEmailSender _email;
    private readonly HashSet<int> _notifiedOrders = new();

    public ShippingNotifier(IEmailSender email) => _email = email;

    public void NotifyShipped(int orderId, string customerEmail, string trackingNumber)
    {
        if (!_notifiedOrders.Add(orderId))
        {
            return;
        }

        var body = $"Good news! Order {orderId} is on its way. Tracking number: {trackingNumber}";

        var sent = false;
        while (!sent)
        {
            try
            {
                _email.Send(customerEmail, "Your order has shipped", body);
                sent = true;
            }
            catch (IOException)
            {
                Thread.Sleep(1000);
            }
        }
    }
}

public interface IEmailSender
{
    void Send(string to, string subject, string body);
}
