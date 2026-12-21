using System;
using TradeR.Services.Models.Market;

namespace TradeR.Services.Models.Backtesting
{
    public record BacktestSummary(
        Guid Id,
        string AssetPair,
        string StrategyName,
        MarketInterval Interval,
        DateTime CreatedOn);
}
