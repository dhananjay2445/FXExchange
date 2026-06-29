using FxExchange.Core.Models;
using FxExchange.Core.Services;

// ---------------------------------------------------------------------------
// Usage:  fxexchange <CURRENCY_PAIR> <AMOUNT>
// Example: fxexchange EUR/DKK 100
// ---------------------------------------------------------------------------

if (args.Length != 2)
{
    Console.Error.WriteLine("Usage: fxexchange <CURRENCY_PAIR> <AMOUNT>");
    Console.Error.WriteLine("Example: fxexchange EUR/DKK 100");
    return 1;
}

// --- Parse currency pair ---
CurrencyPair pair;
try
{
    pair = CurrencyPair.Parse(args[0]);
}
catch (FormatException ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    return 1;
}

// --- Parse amount ---
if (!decimal.TryParse(args[1],
        System.Globalization.NumberStyles.Number,
        System.Globalization.CultureInfo.InvariantCulture,
        out decimal amount) || amount < 0)
{
    Console.Error.WriteLine($"Error: '{args[1]}' is not a valid non-negative number.");
    return 1;
}

// --- Perform exchange ---
var rateProvider = new HardcodedRateProvider();
var exchangeService = new ExchangeService(rateProvider);

try
{
    var result = exchangeService.Exchange(pair, amount);
    Console.WriteLine(result);
    return 0;
}
catch (ArgumentException ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    return 1;
}
