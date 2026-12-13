namespace Sandbox;

/// <summary>
/// Calculates the delivery charge shown at checkout.
/// </summary>
public class ShippingCostCalculator
{
    private const decimal StandardCharge = 4.99m;
    private const decimal ExpressSurcharge = 5.00m;
    private const decimal FreeShippingThreshold = 50.00m;

    public decimal Calculate(decimal orderSubtotal, bool express)
    {
        var charge = orderSubtotal > FreeShippingThreshold ? 0m : StandardCharge;

        if (express)
        {
            charge += ExpressSurcharge;
        }

        return charge;
    }
}
