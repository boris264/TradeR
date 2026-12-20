using Backtester.Engine;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TradeR.Services.Backtesting.Interfaces;
using TradeR.Services.Errors;
using TradeR.Services.Models.Backtesting;
using TradeR.Services.Models.Market;
using TradeR.Services.Models.Trades;
using TradeR.Services.Strategies.Interfaces;
using TradeR.Services.Validators;
using TradeR.SharedKernel.Results;

namespace TradeR.Services.Backtesting
{
    internal class BacktestingService<T> : IBacktestingService<T>
        where T : IMarketContext, new()
    {
        private readonly ILogger<BacktestingService<T>> logger;
        private readonly IServiceScopeFactory serviceScopeFactory;
        private readonly BacktestRequestsValidator validator;

        public BacktestingService(
            ILogger<BacktestingService<T>> logger,
            IServiceScopeFactory serviceScopeFactory,
            BacktestRequestsValidator validator)
        {
            this.logger = logger;
            this.serviceScopeFactory = serviceScopeFactory;
            this.validator = validator;
        }

        public async Task<Result<IReadOnlyList<BacktestResult>>> RunAsync(
            IReadOnlyList<StartBacktestRequest> requests,
            CancellationToken cancellationToken)
        {
            try
            {
                var validationResult = await validator.ValidateAsync(requests, cancellationToken);

                if (validationResult.IsFailure)
                {
                    return Result.Failure<IReadOnlyList<BacktestResult>>(validationResult.Error);
                }

                var results = new BacktestResult[requests.Count];
                await Parallel.ForEachAsync(
                    Enumerable.Range(0, requests.Count),
                    cancellationToken,
                    async (i, c) =>
                    {
                        results[i] = new BacktestResult(requests[i], await RunSingleAsync(requests[i], c));
                    });

                return Result.Success<IReadOnlyList<BacktestResult>>(results);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                logger.LogInformation("The backtests were cancelled.");

                return Result.Failure<IReadOnlyList<BacktestResult>>(BacktestErrors.Cancelled());
            }
            catch (Exception e)
            {
                logger.LogCritical(e, "An error has occurred while running the backtests");

                return Result.Failure<IReadOnlyList<BacktestResult>>(BacktestErrors.Unexpected());
            }
        }

        private async Task<Result<IReadOnlyList<Trade>>> RunSingleAsync(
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
                    return Result.Failure<IReadOnlyList<Trade>>(BacktestErrors.StrategyNotFound(request));
                }

                var engineConfiguration = new EngineConfiguration(
                    request.AssetPair,
                    request.StrategyName,
                    request.From,
                    request.To,
                    request.Interval,
                    request.RiskSize,
                    new T(),
                    request.InitialBalance);

                var engine = new SimulationEngine(
                    engineConfiguration,
                    selectedStrategy,
                    scope);

                var result = await engine.StartAsync(cancellationToken);

                return result.IsSuccess
                    ? Result.Success<IReadOnlyList<Trade>>(result.Value.ToList())
                    : Result.Failure<IReadOnlyList<Trade>>(result.Error);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception e)
            {
                logger.LogCritical(e, "An error has occurred during the backtest {Backtest}", request);

                return Result.Failure<IReadOnlyList<Trade>>(BacktestErrors.Unexpected());
            }
        }
    }
}
