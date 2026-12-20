using System.Collections.Generic;
using TradeR.Services.Models.Trades;
using TradeR.SharedKernel.Results;

namespace TradeR.Services.Models.Backtesting
{
    public record BacktestResult(
        StartBacktestRequest Request,
        Result<IReadOnlyList<Trade>> Trades);
}
