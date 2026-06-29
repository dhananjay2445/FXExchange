namespace FxExchange.Core.Interfaces;

/// <summary>
/// Provides exchange rates expressed as "units of DKK per 1 unit of the currency".
/// </summary>
public interface IExchangeRateProvider
{
    /// <summary>
    /// Returns the DKK rate for the given ISO currency code,
    /// i.e. how many DKK equals 1 unit of <paramref name="currencyIso"/>.
    /// </summary>
    /// <exception cref="ArgumentException">Thrown when the currency is unknown.</exception>
    decimal GetRateInDkk(string currencyIso);

    /// <summary>
    /// Returns true if the provider knows about the given currency code.
    /// </summary>
    bool IsKnownCurrency(string currencyIso);
}
