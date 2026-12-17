using Backtester.Engine;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TradeR.Services.Models.Trades;
using TradeR.SharedKernel.Results;

namespace TradeR.Services.Backtesting.Interfaces
{
    public interface IBacktestingService
    {
        Task<Result<IEnumerable<Trade>>> RunAsync(
            EngineConfiguration engineConfiguration,
            CancellationToken cancellationToken);
    }
}
