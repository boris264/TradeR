using System.Net.Http.Json;
using TradeR.UI.Models;

namespace TradeR.UI.Api
{
    public class BacktestsApiClient : IBacktestsApiClient
    {
        private readonly HttpClient httpClient;

        public BacktestsApiClient(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public Task<ApiResult<Guid>> StartKrakenBacktestAsync(
            StartBacktestRequest request,
            CancellationToken cancellationToken = default)
        {
            return httpClient.SendForResultAsync<Guid>(
                new HttpRequestMessage(HttpMethod.Post, "api/kraken-backtests")
                {
                    Content = JsonContent.Create(request),
                },
                cancellationToken);
        }

        public Task<ApiResult<PagedList<BacktestSummary>>> GetBacktestsAsync(
            int page = 1,
            int pageSize = 50,
            CancellationToken cancellationToken = default)
        {
            return GetAsync<PagedList<BacktestSummary>>(
                $"api/backtests?page={page}&pageSize={pageSize}",
                cancellationToken);
        }

        public Task<ApiResult<BacktestInformation>> GetInformationAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            return GetAsync<BacktestInformation>($"api/backtests/{id}", cancellationToken);
        }

        public Task<ApiResult<BacktestMetrics>> GetMetricsAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            return GetAsync<BacktestMetrics>($"api/backtests/{id}/metrics", cancellationToken);
        }

        public Task<ApiResult<PagedList<Trade>>> GetTradesAsync(
            Guid id,
            int page = 1,
            int pageSize = 50,
            CancellationToken cancellationToken = default)
        {
            return GetAsync<PagedList<Trade>>(
                $"api/backtests/{id}/trades?page={page}&pageSize={pageSize}",
                cancellationToken);
        }

        private Task<ApiResult<T>> GetAsync<T>(string requestUri, CancellationToken cancellationToken)
        {
            return httpClient.SendForResultAsync<T>(
                new HttpRequestMessage(HttpMethod.Get, requestUri),
                cancellationToken);
        }
    }
}
