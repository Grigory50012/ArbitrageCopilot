using ArbitrageCopilot.CurrentMarketData.Contracts;

namespace ArbitrageCopilot.Arbitrage;

/// <summary>Reads the current quotes and returns the arbitrage snapshot computed from them.</summary>
internal sealed class ArbitrageQuotes(ICurrentMarketDataModule rates, ArbitrageSnapshotCache snapshots)
{
    internal async Task<ArbitrageSnapshot> GetSnapshotAsync(CancellationToken cancellationToken)
    {
        var current = await rates.GetCurrentMarketDataAsync(cancellationToken);
        return await snapshots.GetAsync(current, cancellationToken);
    }
}
