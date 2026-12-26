namespace ArbitrageCopilot.CurrentMarketData.GetExchangeStatus;

/// <summary>
/// Whether the exchange delivers quotes. LastSuccessOnUtc is null until its first quotes; ErrorCode
/// (such as Exchange.GeoRestricted) is the last failure since then, null when there was none.
/// </summary>
public sealed record ExchangeStatusDto(string Exchange, bool Responding, DateTime? LastSuccessOnUtc, string? ErrorCode);
