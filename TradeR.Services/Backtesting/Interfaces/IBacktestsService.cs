using System;
using System.Threading;
using System.Threading.Tasks;
using TradeR.Services.Models.Backtesting;
using TradeR.Services.Models.Trades;
using TradeR.SharedKernel.Pagination;
using TradeR.SharedKernel.Results;

namespace TradeR.Services.Backtesting.Interfaces
{
    public interface IBacktestsService
    {
        Task<Result<BacktestMetrics>> GetMetricsAsync(
            Guid id,
            CancellationToken cancellationToken = default);

        Task<Result<BacktestInformation>> GetInformationAsync(
            Guid id,
            CancellationToken cancellationToken = default);

        Task<Result<PagedList<Trade>>> GetTradesAsync(
            Guid id,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default);

        Task<Result<PagedList<BacktestSummary>>> GetBacktestsAsync(
            int page,
            int pageSize,
            CancellationToken cancellationToken = default);
    }
}
