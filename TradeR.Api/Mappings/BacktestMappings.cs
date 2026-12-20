using TradeR.Infrastructure.Mappings;
using TradeR.Infrastructure.Models.Db;
using TradeR.Services.Models.Backtesting;

namespace TradeR.Api.Mappings
{
    public static class BacktestMappings
    {
        public static Backtest ToBacktest(this BacktestResult source)
            => new Backtest()
            {
                Instrument = source.Request.AssetPair,
                StrategyName = source.Request.StrategyName,
                IntervalMinutes = source.Request.Interval,
                From = source.Request.From,
                To = source.Request.To,
                InitialBalance = source.Request.InitialBalance,
                RiskSize = source.Request.RiskSize,
                Trades = source.Trades.Value
                    .Select(x => x.ToTrade())
                    .ToList(),
            };
    }
}
