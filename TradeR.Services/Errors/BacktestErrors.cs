using System;
using TradeR.Services.Models.Backtesting;
using TradeR.Services.Models.Market;

namespace TradeR.Services.Errors
{
    public static class BacktestErrors
    {
        public static ServiceError NoRequests()
        {
            return new ServiceError("Backtests.NoRequests", "At least one backtest is required.", ErrorType.Validation);
        }

        public static ServiceError InvalidRequest(StartBacktestRequest request, string reason)
        {
            return new ServiceError("Backtests.InvalidRequest", $"{Describe(request)}: {reason}", ErrorType.Validation);
        }

        public static ServiceError BacktestNotFound(Guid id)
        {
            return new ServiceError(
                "Backtests.BacktestNotFound",
                $"Backtest {id} doesn't exist.",
                ErrorType.NotFound);
        }

        public static ServiceError StrategyNotFound(StartBacktestRequest request)
        {
            return new ServiceError(
                "Backtests.StrategyNotFound",
                $"{Describe(request)}: the strategy doesn't exist.",
                ErrorType.NotFound);
        }

        public static ServiceError AssetPairNotFound(StartBacktestRequest request)
        {
            return new ServiceError(
                "Backtests.AssetPairNotFound",
                $"{Describe(request)}: the asset pair doesn't exist.",
                ErrorType.NotFound);
        }

        public static ServiceError NoCandles(StartBacktestRequest request)
        {
            return new ServiceError(
                "Backtests.NoCandles",
                $"{Describe(request)}: the asset pair has no candles at this interval.",
                ErrorType.NotFound);
        }

        public static ServiceError NoTrades(Guid id)
        {
            return new ServiceError(
                "Backtests.NoTrades",
                $"Backtest {id}: no trades were found.",
                ErrorType.NotFound);
        }

        public static ServiceError InvalidPage(int page, int pageSize, int maxPageSize)
        {
            return new ServiceError(
                "Backtests.InvalidPage",
                $"The page must be at least 1 and the page size between 1 and {maxPageSize}, but they were {page} and {pageSize}.",
                ErrorType.Validation);
        }

        public static ServiceError PeriodNotAvailable(StartBacktestRequest request, AssetPairTimeRange timeRange)
        {
            return new ServiceError(
                "Backtests.PeriodNotAvailable",
                $"{Describe(request)}: the period {request.From:yyyy-MM-dd HH:mm} to {request.To:yyyy-MM-dd HH:mm} is outside " +
                $"the available data, {timeRange.AvailableFrom:yyyy-MM-dd HH:mm} to {timeRange.AvailableTo:yyyy-MM-dd HH:mm}.",
                ErrorType.Validation);
        }

        public static ServiceError Cancelled()
        {
            return new ServiceError("Backtests.Cancelled", "The backtests were cancelled.", ErrorType.Cancelled);
        }

        public static ServiceError Unexpected()
        {
            return new ServiceError("Backtests.Unexpected", "An unexpected error occurred during the backtest.", ErrorType.Failure);
        }

        private static string Describe(StartBacktestRequest request)
        {
            return $"Backtest \"{request.StrategyName}\" on \"{request.AssetPair}\" ({request.Interval})";
        }
    }
}
