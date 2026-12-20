using System;
using System.Threading;
using System.Threading.Tasks;
using TradeR.Infrastructure.Models.Db;
using TradeR.SharedKernel.Results;

namespace TradeR.Infrastructure.Repositories.Interfaces
{
    public interface IBacktestsRepository
    {
        Task<Result<Guid>> CreateAsync(Backtest backtest, CancellationToken cancellationToken = default);
    }
}
