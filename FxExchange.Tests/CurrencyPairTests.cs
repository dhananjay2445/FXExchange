using FluentAssertions;
using FxExchange.Core.Models;
using Xunit;

namespace FxExchange.Tests;

public class CurrencyPairTests
{
    [Theory]
    [InlineData("EUR/DKK", "EUR", "DKK")]
    [InlineData("usd/gbp", "USD", "GBP")] // case-insensitive input
    [InlineData("eur/usd", "EUR", "USD")]
    [InlineData(" NOK / SEK ", "NOK", "SEK")] // whitespace tolerance
    public void Parse_ValidInput_ReturnsCurrencyPair(string input, string expectedBase, string expectedQuote)
    {
        var pair = CurrencyPair.Parse(input);

        pair.BaseCurrency.Should().Be(expectedBase);
        pair.QuoteCurrency.Should().Be(expectedQuote);
    }

    [Theory]
    [InlineData("EURDKK")]      // missing slash
    [InlineData("EUR/")]        // empty quote
    [InlineData("/DKK")]        // empty base
    [InlineData("EUR/DKK/USD")] // too many parts
    [InlineData("")]            // empty string
    public void Parse_InvalidFormat_ThrowsException(string input)
    {
        var act = () => CurrencyPair.Parse(input);
        act.Should().Throw<Exception>();
    }

    [Fact]
    public void ToString_ReturnsSlashDelimitedPair()
    {
        var pair = new CurrencyPair("EUR", "DKK");
        pair.ToString().Should().Be("EUR/DKK");
    }

    [Fact]
    public void Equality_SamePairs_AreEqual()
    {
        var a = new CurrencyPair("EUR", "DKK");
        var b = new CurrencyPair("EUR", "DKK");
        a.Should().Be(b);
    }
}
