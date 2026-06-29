namespace FxExchange.Core.Models;

/// <summary>
/// Holds the outcome of a currency exchange operation.
/// </summary>
public record ExchangeResult(
    CurrencyPair Pair,
    decimal InputAmount,
    decimal OutputAmount,
    decimal Rate)
{
    public override string ToString() =>
        $"{InputAmount:F4} {Pair.BaseCurrency} = {OutputAmount:F4} {Pair.QuoteCurrency} (rate: {Rate:F6})";
}
