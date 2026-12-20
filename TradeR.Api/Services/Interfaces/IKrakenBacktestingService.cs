using TradeR.Services.Models.Backtesting;
using TradeR.SharedKernel.Results;

namespace TradeR.Api.Services.Interfaces
{
    public interface IKrakenBacktestingService
    {
        Task<Result<Guid>> RunAsync(
            StartBacktestRequest request,
            CancellationToken cancellationToken = default);
    }
}
