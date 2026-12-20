using System;
using System.Threading;
using System.Threading.Tasks;
using TradeR.Services.Models.Backtesting;
using TradeR.SharedKernel.Results;

namespace TradeR.Services.Interfaces
{
    public interface IBacktestsRepository
    {
        Task<Result<Guid>> CreateAsync(Backtest backtest, CancellationToken cancellationToken = default);

        Task<BacktestInformation?> GetInformationAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
