using Backtester.Backtester.Interfaces;
using Backtester.Mappings;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TradeR.Infrastructure.Configurations.Kraken;
using TradeR.Infrastructure.Interfaces;
using TradeR.Services.Backtesting.Interfaces;
using TradeR.Services.Models.Backtesting;
using TradeR.Services.Models.Trades;

namespace Backtester.Backtester
{
    internal class HistoricalDataBacktester : IBacktester
    {
        private readonly ITradeWriter tradeWriter;
        private readonly ILogger<HistoricalDataBacktester> logger;
        private readonly IBacktestingService<KrakenMarketContext> backtestingService;

        public HistoricalDataBacktester(
            ITradeWriter tradeWriter,
            ILogger<HistoricalDataBacktester> logger,
            IBacktestingService<KrakenMarketContext> backtestingService)
        {
            this.tradeWriter = tradeWriter;
            this.logger = logger;
            this.backtestingService = backtestingService;
        }

        public async Task RunAsync(
            IEnumerable<StartBacktestRequest> requests,
            CancellationToken cancellationToken)
        {
            try
            {
                var producedTrades = new ConcurrentBag<Trade>();
                await Parallel.ForEachAsync(requests, cancellationToken, async (r, c) =>
                {
                    var backtestResult = await backtestingService.RunAsync(
                        r,
                        c);

                    if (backtestResult.IsSuccess)
                    {
                        backtestResult.Value.ToList().ForEach(producedTrades.Add);
                    }
                    else
                    {
                        logger.LogError(
                            "An error occurred with backtest with the parameters {Backtest}, message: {Error}",
                            r,
                            backtestResult.Error);
                    }
                });

                if (producedTrades.IsEmpty)
                {
                    logger.LogInformation("No trades were generated from the selected backtests.");
                    return;
                }

                var saveResult = await tradeWriter.SaveTrades(
                    $"Backtest-{DateTime.Now:HH_mm_dd-MM-yyyy}.xlsx",
                    producedTrades.Select(t => t.ToTradeRow()));

                if (saveResult.IsFailure)
                {
                    logger.LogCritical("Failed to save trades to Excel workbook, error: {Error}", saveResult.Error);
                }
            }
            catch (OperationCanceledException)
            {
                logger.LogInformation("Backtests were cancelled by the user.");
            }
            catch (Exception e)
            {
                logger.LogCritical(e, "An error has occurred during the backtest");
            }
        }
    }
}
