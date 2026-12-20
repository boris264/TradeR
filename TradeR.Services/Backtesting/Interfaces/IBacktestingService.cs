using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TradeR.Services.Models.Backtesting;
using TradeR.Services.Models.Market;
using TradeR.SharedKernel.Results;

namespace TradeR.Services.Backtesting.Interfaces
{
    public interface IBacktestingService<T> where T : IMarketContext, new()
    {
        Task<Result<IReadOnlyList<BacktestResult>>> RunAsync(
            IReadOnlyList<StartBacktestRequest> requests,
            CancellationToken cancellationToken);
    }
}
