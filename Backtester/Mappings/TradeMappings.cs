using TradeR.Infrastructure.Models.Excel;
using TradeR.Services.Models.Trades;

namespace Backtester.Mappings
{
    internal static class TradeMappings
    {
        public static TradeRow ToTradeRow(
            this Trade source)
            => new TradeRow()
            {
                AssetPair = source.AssetPair,
                Interval = source.Interval,
                Strategy = source.Strategy,
                Position = source.Position,
                CoinAmount = source.CoinAmount,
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
                AccountSize = source.AccountSize,
            };
    }
}
