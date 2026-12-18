using System;
using System.Collections.Generic;
using TradeR.Services.Models.Market;

namespace TradeR.Infrastructure.Models.Db
{
    public class Backtest
    {
        public Guid Id { get; set; }

        public required string Instrument { get; set; }

        public required string StrategyName { get; set; }

        public MarketInterval IntervalMinutes { get; set; }

        public DateTime From { get; set; }

        public DateTime To { get; set; }

        public double InitialBalance { get; set; }

        public double RiskSize { get; set; }

        public List<Trade> Trades { get; set; } = new List<Trade>();
    }
}
