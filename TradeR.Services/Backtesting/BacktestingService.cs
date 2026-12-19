using Backtester.Engine;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TradeR.Services.Backtesting.Interfaces;
using TradeR.Services.Models.Backtesting;
using TradeR.Services.Models.Market;
using TradeR.Services.Models.Trades;
using TradeR.Services.Strategies.Interfaces;
using TradeR.SharedKernel.Results;

namespace TradeR.Services.Backtesting
{
    public class BacktestingService<T> : IBacktestingService<T>
        where T : IMarketContext, new()
    {
        private readonly ILogger<BacktestingService<T>> logger;
        private readonly IServiceScopeFactory serviceScopeFactory;

        public BacktestingService(
            ILogger<BacktestingService<T>> logger,
            IServiceScopeFactory serviceScopeFactory)
        {
            this.logger = logger;
            this.serviceScopeFactory = serviceScopeFactory;
        }

        public async Task<Result<IEnumerable<Trade>>> RunAsync(
            StartBacktestRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                using var scope = serviceScopeFactory.CreateScope();

                var selectedStrategy = scope.ServiceProvider
                    .GetServices<IStrategy>()
                    .FirstOrDefault(s => s.Name == request.StrategyName);

                if (selectedStrategy == null)
                {
                    logger.LogWarning(
                        "No strategy named {StrategyName} was found, skipping backtest {Backtest}",
                        request.StrategyName,
                        request);

                    return Result.Failure<IEnumerable<Trade>>(new Error(
                        "BacktestingService.Strategy",
                        "Invalid strategy was selected"));
                }

                var marketContext = new T();
                var engineConfiguration = new EngineConfiguration(
                    request.AssetPair,
                    request.StrategyName,
                    request.From,
                    request.To,
                    request.Interval,
                    request.RiskSize,
                    marketContext,
                    request.InitialBalance);

                var engine = new SimulationEngine(
                    engineConfiguration,
                    selectedStrategy,
                    scope);

                var result = await engine.StartAsync(cancellationToken);

                if (result.IsFailure)
                {
                    logger.LogError(
                        "An error occurred with backtest with the parameters {Backtest}, message: {Error}",
                        engine,
                        result.Error);

                    return Result.Failure<IEnumerable<Trade>>(result.Error);
                }

                return Result.Success(result.Value);
            }
            catch (OperationCanceledException)
            {
                logger.LogInformation("Backtest was cancelled by the user.");

                return Result.Failure<IEnumerable<Trade>>(new Error(
                        "BacktestingService.Engine",
                        "Backtest was cancelled by the user"));
            }
            catch (Exception e)
            {
                logger.LogCritical(e, "An error has occurred during the backtest");

                return Result.Failure<IEnumerable<Trade>>(new Error(
                        "BacktestingService.Engine",
                        "An error occurred during the backtest"));
            }
        }
    }
}
