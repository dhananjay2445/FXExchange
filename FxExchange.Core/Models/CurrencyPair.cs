namespace FxExchange.Core.Models;

/// <summary>
/// Represents an ISO currency pair, e.g. EUR/DKK.
/// </summary>
public record CurrencyPair
{
    public string BaseCurrency { get; init; }
    public string QuoteCurrency { get; init; }

    public CurrencyPair(string baseCurrency, string quoteCurrency)
    {
        BaseCurrency = baseCurrency.ToUpperInvariant();
        QuoteCurrency = quoteCurrency.ToUpperInvariant();
    }

    /// <summary>
    /// Parses a slash-delimited currency pair string, e.g. "EUR/DKK".
    /// </summary>
    public static CurrencyPair Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("Currency pair must not be empty.", nameof(input));

        var parts = input.Split('/');

        if (parts.Length != 2
            || string.IsNullOrWhiteSpace(parts[0])
            || string.IsNullOrWhiteSpace(parts[1]))
            throw new FormatException($"Invalid currency pair format: '{input}'. Expected format: 'BASE/QUOTE' (e.g. EUR/DKK).");

        return new CurrencyPair(parts[0].Trim(), parts[1].Trim());
    }

    public override string ToString() => $"{BaseCurrency}/{QuoteCurrency}";
}
