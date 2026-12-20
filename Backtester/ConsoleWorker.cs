using Backtester.Backtester.Interfaces;
using Backtester.Configurations;
using Backtester.Menu.Interfaces;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TradeR.Services.Models.Backtesting;

namespace Backtester
{
    internal class ConsoleWorker
    {
        private readonly IBacktester backtester;
        private readonly IMenu<IReadOnlyList<StartBacktestRequest>> menu;
        private readonly ILogger<ConsoleWorker> logger;

        private readonly CancellationToken applicationShuttingDownToken;
        private readonly BacktestsConfiguration backtestsConfiguration;

        public ConsoleWorker(
            IBacktester backtester,
            IMenu<IReadOnlyList<StartBacktestRequest>> menu,
            IHostApplicationLifetime hostApplicationLifetime,
            IOptions<BacktestsConfiguration> options,
            ILogger<ConsoleWorker> logger)
        {
            this.backtester = backtester;
            this.menu = menu;
            this.logger = logger;

            applicationShuttingDownToken = hostApplicationLifetime.ApplicationStopping;
            backtestsConfiguration = options.Value;
        }

        public async Task StartAsync()
        {
            IReadOnlyList<StartBacktestRequest> requests;

            if (backtestsConfiguration.Configurations.Count > 0)
            {
                logger.LogInformation(
                    "Found {Count} backtests in the configuration file, processing...",
                    backtestsConfiguration.Configurations.Count);

                requests = backtestsConfiguration.Configurations
                    .Select(ToRequest)
                    .ToList();
            }
            else
            {
                logger.LogInformation(
                    "No backtests found in the configuration file, starting the menu");

                requests = await menu.Prompt(applicationShuttingDownToken);

                if (requests.Count == 0)
                {
                    return;
                }
            }

            await backtester.RunAsync(requests, applicationShuttingDownToken);
        }

        private static StartBacktestRequest ToRequest(BacktestConfiguration configuration)
        {
            return new StartBacktestRequest()
            {
                AssetPair = configuration.AssetPair,
                StrategyName = configuration.StrategyName,
                From = DateTime.SpecifyKind(configuration.From, DateTimeKind.Utc),
                To = DateTime.SpecifyKind(configuration.To, DateTimeKind.Utc),
                Interval = configuration.Interval,
                RiskSize = configuration.RiskSize,
                InitialBalance = configuration.InitialBalance,
            };
        }
    }
}
