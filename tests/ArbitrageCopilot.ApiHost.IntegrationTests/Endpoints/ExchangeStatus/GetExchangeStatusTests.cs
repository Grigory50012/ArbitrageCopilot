using System.Net.Http.Json;
using ArbitrageCopilot.ApiHost.IntegrationTests.Infrastructure;
using ArbitrageCopilot.CurrentMarketData.GetExchangeStatus;
using Xunit;

namespace ArbitrageCopilot.ApiHost.IntegrationTests.Endpoints.ExchangeStatus;

public sealed class GetExchangeStatusTests(OfflineApiFactory factory) : IClassFixture<OfflineApiFactory>
{
    [Fact]
    public async Task GetExchangeStatus_ListsEveryExchange()
    {
        using var client = factory.CreateClient();

        var statuses = await client.GetFromJsonAsync<List<ExchangeStatusDto>>(
            "/api/v1/ExchangeStatus", TestContext.Current.CancellationToken);

        // Nothing polls the exchanges in this host, and it has just started.
        Assert.Equal(
            new[] { "Binance", "Bybit", "OKX" }.Select(exchange => new ExchangeStatusDto(exchange, true, null, null)),
            statuses!.OrderBy(status => status.Exchange, StringComparer.Ordinal));
    }
}
