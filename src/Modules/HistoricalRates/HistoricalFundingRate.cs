using ArbitrageCopilot.ExchangeIntegration.Contracts;
using ArbitrageCopilot.SharedKernel;

namespace ArbitrageCopilot.HistoricalRates;

public sealed record HistoricalFundingRate(
    ExchangeId Exchange,
    Symbol Symbol,
    decimal FundingRate,
    DateTimeOffset FundingTime,
    DateTimeOffset CollectedOnUtc,
    bool IsSpecial = false)
{
    internal static HistoricalFundingRate From(HistoricalRatePoint point) => new(
        point.Exchange, point.Symbol, point.FundingRate, point.FundingTime, point.CollectedOnUtc, point.IsSpecial);
}
