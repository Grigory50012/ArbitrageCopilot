using System.Collections.Concurrent;
using ArbitrageCopilot.CurrentMarketData.CollectCurrentMarketData;
using ArbitrageCopilot.ExchangeIntegration.Contracts;
using ArbitrageCopilot.SharedKernel;
using Microsoft.Extensions.Options;

namespace ArbitrageCopilot.CurrentMarketData;

/// <summary>
/// The latest quote of every pair, kept in memory: after a restart fresh quotes arrive within
/// seconds, so nothing here needs to survive one. Each exchange's quotes are one immutable map
/// replaced as a whole, so a reader always sees a consistent snapshot of an exchange without locks.
/// </summary>
internal sealed class CurrentMarketDataStore(
    TimeProvider timeProvider,
    IOptions<CurrentDataCollectionOptions> options)
{
    /// <summary>
    /// An exchange without a successful poll for longer than this is not responding: about ten polls in a row,
    /// so a single failure is not reported. The dashboard marks a leg's quotes as old after the same time.
    /// </summary>
    internal static readonly TimeSpan NotRespondingAfter = TimeSpan.FromSeconds(30);

    private readonly ConcurrentDictionary<ExchangeId, IReadOnlyDictionary<Symbol, CurrentRateSnapshot>> _exchanges = new();
    private readonly ConcurrentDictionary<ExchangeId, LastPoll> _lastPolls = new();
    private readonly DateTimeOffset _startedOnUtc = timeProvider.GetUtcNow();

    /// <summary>
    /// Stores a successful snapshot of one exchange. A pair missing from it keeps its last quote
    /// until that quote goes stale, so one incomplete response does not hide the pair. Only a contract the
    /// exchange no longer lists as trading is removed at once: its price is frozen and gives a false spread.
    /// </summary>
    public void Store(
        ExchangeId exchange,
        IReadOnlyCollection<CurrentRateSnapshot> snapshots,
        IReadOnlySet<Symbol>? tradingSymbols = null)
    {
        var cutoff = Cutoff();
        var quotes = new Dictionary<Symbol, CurrentRateSnapshot>();
        if (_exchanges.TryGetValue(exchange, out var previous))
        {
            foreach (var (symbol, quote) in previous)
                if (quote.ObservedOnUtc >= cutoff && tradingSymbols?.Contains(symbol) != false)
                    quotes[symbol] = quote;
        }
        foreach (var quote in snapshots)
            if (quote.Exchange == exchange)
                quotes[quote.Symbol] = quote;
        _exchanges[exchange] = quotes;
        _lastPolls[exchange] = new LastPoll(timeProvider.GetUtcNow(), null);
    }

    /// <summary>Remembers why the exchange's last poll failed; the next successful snapshot clears it.</summary>
    public void RecordFailure(ExchangeId exchange, string? errorCode) =>
        _lastPolls[exchange] = new LastPoll(_lastPolls.GetValueOrDefault(exchange)?.SucceededOnUtc, errorCode);

    /// <summary>
    /// State of every supported exchange. It depends on the time of the last success, not on the number of
    /// failures, so a poll that hangs is noticed too. Before the first success the time counts from the start.
    /// </summary>
    public IReadOnlyList<ExchangeStatus> GetStatuses()
    {
        var now = timeProvider.GetUtcNow();
        return ExchangeId.Supported
            .Select(exchange =>
            {
                var last = _lastPolls.GetValueOrDefault(exchange);
                var responding = now - (last?.SucceededOnUtc ?? _startedOnUtc) <= NotRespondingAfter;
                return new ExchangeStatus(exchange, responding, last?.SucceededOnUtc, last?.ErrorCode);
            })
            .ToArray();
    }

    /// <summary>
    /// Quotes not older than <see cref="CurrentDataCollectionOptions.DeactivateMissingAfterMinutes"/>:
    /// an exchange that keeps failing drops out of every reader once its quotes go stale.
    /// </summary>
    public IEnumerable<CurrentRateSnapshot> GetFresh()
    {
        var cutoff = Cutoff();
        return _exchanges.Values
            .SelectMany(quotes => quotes.Values)
            .Where(quote => quote.ObservedOnUtc >= cutoff);
    }

    /// <summary>Whether any exchange has delivered a successful snapshot since the start.</summary>
    public bool HasReceivedQuotes => !_exchanges.IsEmpty;

    /// <summary>Exchanges that have at least one fresh quote.</summary>
    public IReadOnlySet<ExchangeId> FreshExchanges()
    {
        var cutoff = Cutoff();
        return _exchanges
            .Where(entry => entry.Value.Values.Any(quote => quote.ObservedOnUtc >= cutoff))
            .Select(entry => entry.Key)
            .ToHashSet();
    }

    private DateTimeOffset Cutoff() =>
        timeProvider.GetUtcNow().AddMinutes(-options.Value.DeactivateMissingAfterMinutes);

    private sealed record LastPoll(DateTimeOffset? SucceededOnUtc, string? ErrorCode);
}

/// <summary><paramref name="ErrorCode"/> is the last failure since the last success, if any.</summary>
internal sealed record ExchangeStatus(
    ExchangeId Exchange, bool Responding, DateTimeOffset? LastSuccessOnUtc, string? ErrorCode);
