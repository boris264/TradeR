using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TradeR.Services.Models.Trades;
using TradeR.SharedKernel.Results;

namespace Backtester.Engine.Interfaces
{
    internal interface IEngine
    {
        Task<Result<IEnumerable<Trade>>> StartAsync(CancellationToken cancellationToken);
    }
}
