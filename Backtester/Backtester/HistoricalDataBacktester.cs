using Backtester.Backtester.Interfaces;
using Backtester.Mappings;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TradeR.Infrastructure.Configurations.Kraken;
using TradeR.Infrastructure.Interfaces;
using TradeR.Services.Backtesting.Interfaces;
using TradeR.Services.Errors;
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
            IReadOnlyList<StartBacktestRequest> requests,
            CancellationToken cancellationToken)
        {
            try
            {
                var backtestsResult = await backtestingService.RunAsync(requests, cancellationToken);

                if (backtestsResult.IsFailure)
                {
                    if (backtestsResult.Error is ServiceError { Type: ErrorType.Cancelled })
                    {
                        logger.LogInformation("Backtests were cancelled by the user.");
                    }
                    else
                    {
                        logger.LogError("The backtests couldn't be run, error: {Error}", backtestsResult.Error);
                    }

                    return;
                }

                var producedTrades = new List<Trade>();
                foreach (var backtest in backtestsResult.Value)
                {
                    if (backtest.Trades.IsSuccess)
                    {
                        producedTrades.AddRange(backtest.Trades.Value);
                    }
                    else
                    {
                        logger.LogError(
                            "An error occurred with backtest with the parameters {Backtest}, message: {Error}",
                            backtest.Request,
                            backtest.Trades.Error);
                    }
                }

                if (producedTrades.Count == 0)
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
            catch (Exception e)
            {
                logger.LogCritical(e, "An error has occurred during the backtest");
            }
        }
    }
}
