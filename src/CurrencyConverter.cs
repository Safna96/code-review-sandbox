namespace Sandbox;

/// <summary>
/// Converts prices into the customer's display currency.
/// </summary>
public class CurrencyConverter
{
    private static readonly Dictionary<string, double> RatesFromGbp = new()
    {
        ["GBP"] = 1.0,
        ["EUR"] = 1.17,
        ["USD"] = 1.27,
        ["LKR"] = 384.50,
    };

    public double Convert(double amountGbp, string currencyCode)
    {
        if (!RatesFromGbp.TryGetValue(currencyCode, out var rate))
        {
            throw new ArgumentException($"Unknown currency code: {currencyCode}", nameof(currencyCode));
        }

        return Math.Round(amountGbp * rate, 2, MidpointRounding.ToEven);
    }
}
