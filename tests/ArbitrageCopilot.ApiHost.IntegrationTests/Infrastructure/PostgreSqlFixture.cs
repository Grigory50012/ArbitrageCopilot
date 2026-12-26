using ArbitrageCopilot.DatabaseMigrator;
using ArbitrageCopilot.HistoricalRates.Persistence;
using ArbitrageCopilot.Positions.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;
using Xunit;

namespace ArbitrageCopilot.ApiHost.IntegrationTests.Infrastructure;

public sealed class PostgreSqlFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:17-alpine")
        .WithDatabase("arbitrage_copilot_tests")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    private DatabaseResetter _resetter = null!;

    public ArbitrageCopilotApiFactory Factory { get; private set; } = null!;

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();
        Factory = new ArbitrageCopilotApiFactory(_container.GetConnectionString());

        await using (var scope = Factory.Services.CreateAsyncScope())
        {
            await new ModuleDatabaseMigrator(
                scope.ServiceProvider.GetRequiredService<HistoricalRatesDbContext>(),
                scope.ServiceProvider.GetRequiredService<PositionsDbContext>())
                .MigrateAsync(TestContext.Current.CancellationToken);
        }

        _resetter = await DatabaseResetter.CreateAsync(_container.GetConnectionString());
    }

    public async ValueTask DisposeAsync()
    {
        if (Factory is not null)
            await Factory.DisposeAsync();

        await _container.DisposeAsync();
    }

    public Task ResetAsync() => _resetter.ResetAsync();
}
