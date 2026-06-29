using FxExchange.Core.Models;

namespace FxExchange.Core.Interfaces;

public interface IExchangeService
{
    /// <summary>
    /// Converts <paramref name="amount"/> from the base currency to the quote currency
    /// defined by <paramref name="pair"/>.
    /// </summary>
    ExchangeResult Exchange(CurrencyPair pair, decimal amount);
}
