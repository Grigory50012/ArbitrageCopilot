using ArbitrageCopilot.CoinIcons.CoinMarketCap;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ArbitrageCopilot.CoinIcons;

/// <summary>Coin icons for the tables, from CoinMarketCap through a disk cache. Depends on no other module.</summary>
public static class CoinIconsModule
{
    extension(IServiceCollection services)
    {
        public void AddCoinIconsModule(IConfiguration configuration)
        {
            services.TryAddSingleton(TimeProvider.System);
            services.AddOptions<CoinIconsOptions>().Bind(configuration.GetSection(CoinIconsOptions.SectionName));
            services.AddHttpClient(CoinMarketCapClient.HttpClientName, client =>
            {
                client.Timeout = TimeSpan.FromSeconds(10);
                client.DefaultRequestHeaders.UserAgent.ParseAdd("ArbitrageCopilot");
            });
            services.AddSingleton<CoinIconStore>();
            services.AddControllers().AddApplicationPart(typeof(CoinIconsController).Assembly);
        }
    }
}
