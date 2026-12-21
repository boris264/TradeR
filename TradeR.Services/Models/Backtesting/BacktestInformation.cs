using System;
using TradeR.Services.Models.Market;

namespace TradeR.Services.Models.Backtesting
{
    public record BacktestInformation(
        Guid Id,
        string AssetPair,
        string StrategyName,
        MarketInterval Interval,
        DateTime From,
        DateTime To,
        int TradesCount,
        double InitialBalance,
        DateTime CreatedOn);
}
