using System;
using System.Threading;
using System.Threading.Tasks;
using TradeR.Services.Backtesting.Interfaces;
using TradeR.Services.Errors;
using TradeR.Services.Interfaces;
using TradeR.Services.Models.Backtesting;
using TradeR.Services.Models.Trades;
using TradeR.SharedKernel.Pagination;
using TradeR.SharedKernel.Results;

namespace TradeR.Services.Backtesting
{
    internal class BacktestsService : IBacktestsService
    {
        private const int MaxPageSize = 100;

        private readonly IBacktestsRepository backtestsRepository;

        public BacktestsService(IBacktestsRepository backtestsRepository)
        {
            this.backtestsRepository = backtestsRepository;
        }

        public async Task<Result<PagedList<Trade>>> GetTradesAsync(
            Guid id,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            if (page < 1 || pageSize < 1 || pageSize > MaxPageSize)
            {
                return BacktestErrors.InvalidPage(page, pageSize, MaxPageSize);
            }

            var backtest = await backtestsRepository.GetInformationAsync(id, cancellationToken);

            if (backtest == null)
            {
                return BacktestErrors.BacktestNotFound(id);
            }

            var offset = (long)(page - 1) * pageSize;
            var trades = await backtestsRepository.GetTradesPageAsync(id, offset, pageSize, cancellationToken);

            return new PagedList<Trade>(trades, page, pageSize, backtest.TradesCount);
        }

        public async Task<Result<BacktestMetrics>> GetMetricsAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var backtest = await backtestsRepository.GetInformationAsync(id, cancellationToken);

            if (backtest == null)
            {
                return BacktestErrors.BacktestNotFound(id);
            }

            var backtestTrades = await backtestsRepository.GetTradesAsync(id, cancellationToken);

            return MetricsCalculator.Calculate(backtest.Id, backtest.InitialBalance, backtestTrades);
        }

        public async Task<Result<BacktestInformation>> GetInformationAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var information = await backtestsRepository.GetInformationAsync(id, cancellationToken);

            if (information == null)
            {
                return BacktestErrors.BacktestNotFound(id);
            }

            return information;
        }
    }
}
