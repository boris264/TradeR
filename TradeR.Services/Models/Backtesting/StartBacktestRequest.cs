using System;
using TradeR.Services.Models.Market;

namespace TradeR.Services.Models.Backtesting
{
    public record StartBacktestRequest
    {
        public required string AssetPair { get; set; }

        public required string StrategyName { get; set; }

        public DateTime From { get; set; }

        public DateTime To { get; set; }

        public MarketInterval Interval { get; set; }

        public double RiskSize { get; set; }

        public double InitialBalance { get; set; } = 5000.0;
    }
}
