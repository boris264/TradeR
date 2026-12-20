using System;

namespace TradeR.Services.Models.Market
{
    public record AssetPairTimeRange(
        string AssetPair,
        MarketInterval Interval,
        DateTime OldestCandle,
        DateTime NewestCandle)
    {
        public DateTime AvailableFrom => OldestCandle.Date;

        public DateTime AvailableTo => NewestCandle.Date.AddDays(1);
    }
}
