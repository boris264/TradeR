using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TradeR.Services.Models.Backtesting;

namespace Backtester.Backtester.Interfaces
{
    internal interface IBacktester
    {
        Task RunAsync(IReadOnlyList<StartBacktestRequest> requests, CancellationToken cancellationToken);
    }
}
