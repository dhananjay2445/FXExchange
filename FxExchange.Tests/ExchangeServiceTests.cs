using FluentAssertions;
using FxExchange.Core.Interfaces;
using FxExchange.Core.Models;
using FxExchange.Core.Services;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Xunit;

namespace FxExchange.Tests;

public class ExchangeServiceTests
{
    // -----------------------------------------------------------------------
    // Tests using the real HardcodedRateProvider
    // -----------------------------------------------------------------------

    private readonly ExchangeService _service = new(new HardcodedRateProvider());

    [Fact]
    public void Exchange_EurToDkk_CorrectOutput()
    {
        var pair   = new CurrencyPair("EUR", "DKK");
        var result = _service.Exchange(pair, 1m);

        // 1 EUR × (7.4394 DKK/EUR ÷ 1 DKK/DKK) = 7.4394 DKK
        result.OutputAmount.Should().BeApproximately(7.4394m, 0.0001m);
        result.Rate.Should().BeApproximately(7.4394m, 0.0001m);
    }

    [Fact]
    public void Exchange_DkkToEur_CorrectOutput()
    {
        var pair   = new CurrencyPair("DKK", "EUR");
        var result = _service.Exchange(pair, 743.94m);

        // 743.94 DKK ÷ 7.4394 DKK/EUR ≈ 100 EUR
        result.OutputAmount.Should().BeApproximately(100m, 0.0001m);
    }

    [Fact]
    public void Exchange_EurToUsd_CrossRateIsCorrect()
    {
        // EUR/DKK = 7.4394, USD/DKK = 6.6311
        // Expected cross rate = 7.4394 / 6.6311 ≈ 1.12190
        var pair   = new CurrencyPair("EUR", "USD");
        var result = _service.Exchange(pair, 100m);

        decimal expectedRate = 7.4394m / 6.6311m;
        result.Rate.Should().BeApproximately(expectedRate, 0.00001m);
        result.OutputAmount.Should().BeApproximately(100m * expectedRate, 0.0001m);
    }

    [Fact]
    public void Exchange_SameCurrency_ReturnsInputAmount()
    {
        var pair   = new CurrencyPair("EUR", "EUR");
        var result = _service.Exchange(pair, 42m);

        result.OutputAmount.Should().Be(42m);
        result.Rate.Should().Be(1m);
    }

    [Fact]
    public void Exchange_ZeroAmount_ReturnsZero()
    {
        var pair   = new CurrencyPair("EUR", "DKK");
        var result = _service.Exchange(pair, 0m);

        result.OutputAmount.Should().Be(0m);
    }

    [Theory]
    [InlineData("XXX", "DKK")]
    [InlineData("DKK", "XXX")]
    [InlineData("FOO", "BAR")]
    public void Exchange_UnknownCurrency_ThrowsArgumentException(string baseCcy, string quoteCcy)
    {
        var pair = new CurrencyPair(baseCcy, quoteCcy);
        var act  = () => _service.Exchange(pair, 100m);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Exchange_NegativeAmount_ThrowsArgumentOutOfRangeException()
    {
        var pair = new CurrencyPair("EUR", "DKK");
        var act  = () => _service.Exchange(pair, -1m);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    // -----------------------------------------------------------------------
    // Tests using a mocked IExchangeRateProvider (via NSubstitute)
    // Demonstrates that ExchangeService is correctly decoupled from rate source.
    // -----------------------------------------------------------------------

    [Fact]
    public void Exchange_DelegatesToProviderForBothCurrencies()
    {
        var mockProvider = Substitute.For<IExchangeRateProvider>();
        mockProvider.IsKnownCurrency("AAA").Returns(true);
        mockProvider.IsKnownCurrency("BBB").Returns(true);
        mockProvider.GetRateInDkk("AAA").Returns(2m);
        mockProvider.GetRateInDkk("BBB").Returns(4m);

        var service = new ExchangeService(mockProvider);
        var result  = service.Exchange(new CurrencyPair("AAA", "BBB"), 100m);

        // Rate = 2 / 4 = 0.5 → 100 * 0.5 = 50
        result.OutputAmount.Should().Be(50m);
        result.Rate.Should().Be(0.5m);
    }

    [Fact]
    public void Exchange_ProviderThrowsForUnknownBase_ExceptionPropagates()
    {
        var mockProvider = Substitute.For<IExchangeRateProvider>();
        mockProvider.IsKnownCurrency("ZZZ").Returns(false);
        mockProvider.IsKnownCurrency("DKK").Returns(true);

        var service = new ExchangeService(mockProvider);
        var act     = () => service.Exchange(new CurrencyPair("ZZZ", "DKK"), 100m);

        act.Should().Throw<ArgumentException>().WithMessage("*ZZZ*");
    }

    [Fact]
    public void Constructor_NullProvider_ThrowsArgumentNullException()
    {
        var act = () => new ExchangeService(null!);
        act.Should().Throw<ArgumentNullException>();
    }
}
