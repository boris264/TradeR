using Backtester.Backtester;
using Backtester.Backtester.Interfaces;
using Backtester.Configurations;
using Backtester.Menu;
using Backtester.Menu.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TradeR.Infrastructure.DependencyInjection;
using TradeR.Services.DependencyInjection;
using TradeR.Services.Models.Backtesting;

namespace Backtester
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var hostBuilder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings()
            {
                ContentRootPath = AppContext.BaseDirectory
            });

            hostBuilder.Configuration
                .AddUserSecrets<Program>()
                .AddJsonFile("backtests.json", optional: true);

            hostBuilder.Services
                .AddOptions<BacktestsConfiguration>()
                .Bind(hostBuilder.Configuration.GetSection(BacktestsConfiguration.SectionName));

            hostBuilder.Services.AddInfrastructureServices(hostBuilder.Configuration);
            hostBuilder.Services.AddBacktesting();
            hostBuilder.Services.AddSingleton<IMenu<IReadOnlyList<StartBacktestRequest>>, BacktestingMenu>();
            hostBuilder.Services.AddSingleton<ConsoleWorker>();
            hostBuilder.Services.AddScoped<IBacktester, HistoricalDataBacktester>();

            var host = hostBuilder.Build();

            using var scope = host.Services.CreateScope();

            var consoleWorker = scope.ServiceProvider.GetRequiredService<ConsoleWorker>();
            await consoleWorker.StartAsync();
        }
    }
}
