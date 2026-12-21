using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TradeR.Services.Models.Backtesting;
using TradeR.Services.Models.Trades;
using TradeR.SharedKernel.Results;

namespace TradeR.Services.Interfaces
{
    public interface IBacktestsRepository
    {
        Task<Result<Guid>> CreateAsync(Backtest backtest, CancellationToken cancellationToken = default);

        Task<BacktestInformation?> GetInformationAsync(Guid id, CancellationToken cancellationToken = default);

        Task<IEnumerable<Trade>> GetTradesAsync(Guid id, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Trade>> GetTradesPageAsync(
            Guid id,
            long offset,
            int count,
            CancellationToken cancellationToken = default);

        Task<int> CountAsync(CancellationToken cancellationToken = default);

        Task<IReadOnlyList<BacktestSummary>> GetSummariesPageAsync(
            long offset,
            int count,
            CancellationToken cancellationToken = default);
    }
}
