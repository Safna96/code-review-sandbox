namespace Sandbox;

/// <summary>
/// Filters the order history shown on the customer's account page.
/// </summary>
public class OrderDateFilter
{
    public IReadOnlyList<Order> Filter(IEnumerable<Order> orders, DateTime? start, DateTime end)
    {
        if (end.Date < start.Value.Date)
        {
            throw new ArgumentException("The end date cannot be before the start date.");
        }

        return orders
            .Where(o => o.PlacedAt.Date >= start.Value.Date && o.PlacedAt.Date <= end.Date)
            .OrderBy(o => o.PlacedAt)
            .ToList();
    }
}

public record Order(int Id, DateTime PlacedAt, decimal Total);
