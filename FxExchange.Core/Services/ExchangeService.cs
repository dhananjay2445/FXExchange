using FxExchange.Core.Interfaces;
using FxExchange.Core.Models;

namespace FxExchange.Core.Services;

/// <summary>
/// Converts an amount between any two currencies supported by the provider.
///
/// Strategy:
///   1. Validate both currencies are known.
///   2. Convert the input amount to DKK using the base-currency rate.
///   3. Convert the DKK amount to the target currency using the quote-currency rate.
///
/// This two-step approach (everything via DKK as a "pivot" currency) means we
/// only need N rates instead of N² cross-rates, which is the real-world industry norm.
/// </summary>
public class ExchangeService : IExchangeService
{
    private readonly IExchangeRateProvider _rateProvider;

    public ExchangeService(IExchangeRateProvider rateProvider)
    {
        _rateProvider = rateProvider ?? throw new ArgumentNullException(nameof(rateProvider));
    }

    public ExchangeResult Exchange(CurrencyPair pair, decimal amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be non-negative.");

        // Validate both legs
        if (!_rateProvider.IsKnownCurrency(pair.BaseCurrency))
            throw new ArgumentException($"Unknown currency: '{pair.BaseCurrency}'.");

        if (!_rateProvider.IsKnownCurrency(pair.QuoteCurrency))
            throw new ArgumentException($"Unknown currency: '{pair.QuoteCurrency}'.");

        // Same-currency shortcut
        if (pair.BaseCurrency == pair.QuoteCurrency)
            return new ExchangeResult(pair, amount, amount, 1m);

        decimal baseRateInDkk  = _rateProvider.GetRateInDkk(pair.BaseCurrency);
        decimal quoteRateInDkk = _rateProvider.GetRateInDkk(pair.QuoteCurrency);

        // Cross rate: BASE → DKK → QUOTE
        decimal crossRate   = baseRateInDkk / quoteRateInDkk;
        decimal outputAmount = amount * crossRate;

        return new ExchangeResult(pair, amount, outputAmount, crossRate);
    }
}
