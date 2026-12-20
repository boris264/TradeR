using TradeR.Infrastructure.Models.Db;

namespace TradeR.Infrastructure.Mappings
{
    public static class TradeMappings
    {
        public static Trade ToTrade(this TradeR.Services.Models.Trades.Trade source)
            => new Trade()
            {
                Direction = source.Position,
                Amount = source.CoinAmount,
                BoughtAmount = source.BoughtAmount,
                Currency = source.Currency,
                OpenPrice = source.OpenPrice,
                ClosePrice = source.ClosePrice,
                TotalFees = source.Fees,
                ProfitAndLoss = source.PnL,
                OpenTime = source.OpenTime,
                CloseTime = source.CloseTime,
                EntryReason = source.EntryReason,
                ExitReason = source.ExitReason,
            };
    }
}
