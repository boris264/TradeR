using TradeR.UI.Models;

namespace TradeR.UI.Api
{
    public interface IBacktestsApiClient
    {
        Task<ApiResult<Guid>> StartKrakenBacktestAsync(
            StartBacktestRequest request,
            CancellationToken cancellationToken = default);

        Task<ApiResult<PagedList<BacktestSummary>>> GetBacktestsAsync(
            int page = 1,
            int pageSize = 50,
            CancellationToken cancellationToken = default);

        Task<ApiResult<BacktestInformation>> GetInformationAsync(
            Guid id,
            CancellationToken cancellationToken = default);

        Task<ApiResult<BacktestMetrics>> GetMetricsAsync(
            Guid id,
            CancellationToken cancellationToken = default);

        Task<ApiResult<PagedList<Trade>>> GetTradesAsync(
            Guid id,
            int page = 1,
            int pageSize = 50,
            CancellationToken cancellationToken = default);
    }
}
