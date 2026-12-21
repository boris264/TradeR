using TradeR.Infrastructure.Models.Excel;
using TradeR.Services.Models.Backtesting;
using TradeR.Services.Models.Trades;

namespace Backtester.Mappings
{
    internal static class TradeMappings
    {
        public static TradeRow ToTradeRow(
            this Trade source,
            StartBacktestRequest request)
            => new TradeRow()
            {
                AssetPair = request.AssetPair,
                Interval = request.Interval,
                Strategy = request.StrategyName,
                Position = source.Position,
                CoinAmount = source.Amount,
                BoughtAmount = source.BoughtAmount,
                Currency = source.Currency,
                OpenPrice = source.OpenPrice,
                ClosePrice = source.ClosePrice,
                Fees = source.Fees,
                PnL = source.PnL,
                OpenTime = source.OpenTime,
                CloseTime = source.CloseTime,
                EntryReason = source.EntryReason,
                ExitReason = source.ExitReason,
                AccountSize = request.InitialBalance,
            };
    }
}
