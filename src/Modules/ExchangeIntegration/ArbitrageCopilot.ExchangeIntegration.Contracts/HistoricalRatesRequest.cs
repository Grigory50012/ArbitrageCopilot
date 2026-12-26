using ArbitrageCopilot.SharedKernel;

namespace ArbitrageCopilot.ExchangeIntegration.Contracts;

public sealed record HistoricalRatesRequest(
    ExchangeId Exchange,
    Symbol Symbol,
    DateTimeOffset From,
    DateTimeOffset To);
