using ArbitrageCopilot.CurrentMarketData.CollectCurrentMarketData;
using ArbitrageCopilot.ExchangeIntegration.Contracts;
using ArbitrageCopilot.SharedKernel;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace ArbitrageCopilot.CurrentMarketData.UnitTests;

public sealed class ExchangeStatusTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 26, 12, 0, 0, TimeSpan.Zero);
    private static readonly ExchangeId Bybit = ExchangeId.Parse("Bybit");

    private readonly FakeTimeProvider _clock = new(Now);
    private readonly CurrentMarketDataStore _store;

    public ExchangeStatusTests() =>
        _store = new CurrentMarketDataStore(_clock, Options.Create(new CurrentDataCollectionOptions()));

    [Fact]
    public void ShortFailure_StillResponds()
    {
        StoreQuote();
        _clock.Advance(TimeSpan.FromSeconds(30));
        _store.RecordFailure(Bybit, "Exchange.Timeout");

        Assert.True(BybitStatus().Responding);
    }

    [Fact]
    public void LongFailure_DoesNotRespond_AndTellsTheReasonAndLastSuccess()
    {
        StoreQuote();
        _clock.Advance(TimeSpan.FromSeconds(31));
        _store.RecordFailure(Bybit, "Exchange.GeoRestricted");

        Assert.Equal(new ExchangeStatus(Bybit, false, Now, "Exchange.GeoRestricted"), BybitStatus());
    }

    [Fact]
    public void HangingPoll_DoesNotRespond_WithoutAnyRecordedFailure()
    {
        StoreQuote();
        _clock.Advance(TimeSpan.FromSeconds(31));

        Assert.Equal(new ExchangeStatus(Bybit, false, Now, null), BybitStatus());
    }

    [Fact]
    public void NoQuotesSinceTheStart_CountsFromTheStart()
    {
        _store.RecordFailure(Bybit, "Exchange.Network");
        Assert.True(BybitStatus().Responding);

        _clock.Advance(TimeSpan.FromSeconds(31));
        Assert.Equal(new ExchangeStatus(Bybit, false, null, "Exchange.Network"), BybitStatus());
    }

    [Fact]
    public void FirstSuccess_RecoversAndClearsTheReason()
    {
        _store.RecordFailure(Bybit, "Exchange.Network");
        _clock.Advance(TimeSpan.FromMinutes(10));
        StoreQuote();

        Assert.Equal(new ExchangeStatus(Bybit, true, _clock.GetUtcNow(), null), BybitStatus());
    }

    private ExchangeStatus BybitStatus() => Assert.Single(_store.GetStatuses(), status => status.Exchange == Bybit);

    private void StoreQuote() => _store.Store(Bybit,
        [new CurrentRateSnapshot(Bybit, Symbol.Create("BTC-USDT"), 100m, 0.0001m, 8, null, _clock.GetUtcNow())]);
}
