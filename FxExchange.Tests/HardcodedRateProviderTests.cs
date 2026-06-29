using FluentAssertions;
using FxExchange.Core.Services;
using Xunit;

namespace FxExchange.Tests;

public class HardcodedRateProviderTests
{
    private readonly HardcodedRateProvider _provider = new();

    [Theory]
    [InlineData("DKK", 1.0)]
    [InlineData("EUR", 7.4394)]
    [InlineData("USD", 6.6311)]
    [InlineData("GBP", 8.5285)]
    [InlineData("SEK", 0.7610)]
    [InlineData("NOK", 0.7840)]
    [InlineData("CHF", 6.8358)]
    [InlineData("JPY", 0.059740)]
    public void GetRateInDkk_KnownCurrency_ReturnsCorrectRate(string iso, double expectedRate)
    {
        var rate = _provider.GetRateInDkk(iso);
        rate.Should().BeApproximately((decimal)expectedRate, precision: 0.000001m);
    }

    [Fact]
    public void GetRateInDkk_UnknownCurrency_ThrowsArgumentException()
    {
        var act = () => _provider.GetRateInDkk("XYZ");
        act.Should().Throw<ArgumentException>().WithMessage("*XYZ*");
    }

    [Theory]
    [InlineData("EUR", true)]
    [InlineData("DKK", true)]
    [InlineData("XYZ", false)]
    [InlineData("eur", true)] // case-insensitive
    public void IsKnownCurrency_ReturnsExpectedResult(string iso, bool expected)
    {
        _provider.IsKnownCurrency(iso).Should().Be(expected);
    }
}
