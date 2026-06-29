using FxExchange.Core.Interfaces;

namespace FxExchange.Core.Services;

/// <summary>
/// Provides exchange rates sourced from the static table in the exercise specification.
/// Rates are stored as DKK per 1 unit of the foreign currency.
///
/// The original table gives "DKK per 100 units", so each value is divided by 100 on construction.
///
/// DKK itself is handled as the identity rate (1.0).
/// </summary>
public class HardcodedRateProvider : IExchangeRateProvider
{
    // Key: ISO currency code (upper-case)
    // Value: DKK per 1 unit of that currency
    private static readonly IReadOnlyDictionary<string, decimal> Rates =
        new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
        {
            { "DKK", 1m },
            { "EUR", 743.94m  / 100 },
            { "USD", 663.11m  / 100 },
            { "GBP", 852.85m  / 100 },
            { "SEK",  76.10m  / 100 },
            { "NOK",  78.40m  / 100 },
            { "CHF", 683.58m  / 100 },
            { "JPY",   5.9740m / 100 },
        };

    public decimal GetRateInDkk(string currencyIso)
    {
        if (Rates.TryGetValue(currencyIso, out var rate))
            return rate;

        throw new ArgumentException($"Unknown currency: '{currencyIso}'.");
    }

    public bool IsKnownCurrency(string currencyIso) =>
        Rates.ContainsKey(currencyIso);
}
