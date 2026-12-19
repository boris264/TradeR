using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TradeR.Services.Models.Backtesting;
using TradeR.Services.Models.Market;
using TradeR.Services.Models.Trades;
using TradeR.SharedKernel.Results;

namespace TradeR.Services.Backtesting.Interfaces
{
    public interface IBacktestingService<T> where T : IMarketContext, new()
    {
        Task<Result<IEnumerable<Trade>>> RunAsync(
            StartBacktestRequest request,
            CancellationToken cancellationToken);
    }
}
