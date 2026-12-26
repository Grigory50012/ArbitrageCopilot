using ArbitrageCopilot.SharedKernel;

namespace ArbitrageCopilot.HistoricalRates.Persistence;

public sealed record LatestPayment(ExchangeId Exchange, Symbol Symbol, DateTimeOffset FundingTime);
