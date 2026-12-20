using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TradeR.Services.Errors;
using TradeR.Services.Interfaces;
using TradeR.Services.Models.Backtesting;
using TradeR.Services.Models.Market;
using TradeR.SharedKernel.Results;

namespace TradeR.Services.Validators
{
    internal sealed class BacktestRequestsValidator
    {
        private readonly IStrategiesRepository strategiesRepository;
        private readonly IAssetPairsRepository assetPairsRepository;

        public BacktestRequestsValidator(
            IStrategiesRepository strategiesRepository,
            IAssetPairsRepository assetPairsRepository)
        {
            this.strategiesRepository = strategiesRepository;
            this.assetPairsRepository = assetPairsRepository;
        }

        public async Task<Result> ValidateAsync(
            IReadOnlyList<StartBacktestRequest> requests,
            CancellationToken cancellationToken)
        {
            if (requests.Count == 0)
            {
                return Result.Failure(BacktestErrors.NoRequests());
            }

            foreach (var request in requests)
            {
                var reason = GetInvalidValueReason(request);

                if (reason != null)
                {
                    return Result.Failure(BacktestErrors.InvalidRequest(request, reason));
                }
            }

            var strategyNames = (await strategiesRepository.GetNamesAsync(cancellationToken)).ToHashSet();
            var missingAssetPairs = await assetPairsRepository.GetMissingAssetPairsAsync(
                requests.Select(r => r.AssetPair).Distinct(),
                cancellationToken);
            var timeRanges = (await assetPairsRepository.GetTimeRangesAsync(
                requests.Select(ToAssetPairInterval).Distinct(),
                cancellationToken))
                .ToDictionary(r => new AssetPairInterval(r.AssetPair, r.Interval));

            foreach (var request in requests)
            {
                if (!strategyNames.Contains(request.StrategyName))
                {
                    return Result.Failure(BacktestErrors.StrategyNotFound(request));
                }

                if (missingAssetPairs.Contains(request.AssetPair))
                {
                    return Result.Failure(BacktestErrors.AssetPairNotFound(request));
                }

                if (!timeRanges.TryGetValue(ToAssetPairInterval(request), out var timeRange))
                {
                    return Result.Failure(BacktestErrors.NoCandles(request));
                }

                if (request.From < timeRange.AvailableFrom || request.To > timeRange.AvailableTo)
                {
                    return Result.Failure(BacktestErrors.PeriodNotAvailable(request, timeRange));
                }
            }

            return Result.Success();
        }

        private static string? GetInvalidValueReason(StartBacktestRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.AssetPair))
            {
                return "the asset pair is required.";
            }

            if (string.IsNullOrWhiteSpace(request.StrategyName))
            {
                return "the strategy name is required.";
            }

            if (!Enum.IsDefined(request.Interval))
            {
                return "the interval isn't supported.";
            }

            if (request.From.Kind != DateTimeKind.Utc || request.To.Kind != DateTimeKind.Utc)
            {
                return "From and To must be in UTC.";
            }

            if (request.From >= request.To)
            {
                return "From must be before To.";
            }

            if (!(request.RiskSize > 0 && request.RiskSize <= 1))
            {
                return "the risk size must be greater than 0 and at most 1.";
            }

            if (!(request.InitialBalance > 0 && double.IsFinite(request.InitialBalance)))
            {
                return "the initial balance must be greater than 0.";
            }

            return null;
        }

        private static AssetPairInterval ToAssetPairInterval(StartBacktestRequest request)
        {
            return new AssetPairInterval(request.AssetPair, request.Interval);
        }
    }
}
