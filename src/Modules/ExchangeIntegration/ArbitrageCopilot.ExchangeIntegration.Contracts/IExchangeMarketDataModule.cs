using ArbitrageCopilot.SharedKernel;

namespace ArbitrageCopilot.ExchangeIntegration.Contracts;

public interface IExchangeMarketDataModule
{
    Task<Result<CurrentRates>> GetCurrentRatesAsync(
        ExchangeId exchange,
        CancellationToken cancellationToken);

    Task<Result<IReadOnlyList<HistoricalRatePoint>>> GetHistoricalRatesAsync(
        HistoricalRatesRequest request,
        CancellationToken cancellationToken);
}
