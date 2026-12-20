using System;

namespace TradeR.Services.Models.Backtesting
{
    public class BacktestMetrics
    {
        public Guid Id { get; set; }

        public int TradesCount { get; set; }

        public double PercentageWinrate { get; set; }

        public double NetProfitAndLoss { get; set; }

        public double PercentageReturn { get; set; }

        public double? ProfitFactor { get; set; }

        public double TotalFees { get; set; }

        public double AverageWin { get; set; }

        public double AverageLoss { get; set; }

        public double GrossProfit { get; set; }

        public double GrossLoss { get; set; }

        public double LargestWin { get; set; }

        public double LargestLoss { get; set; }

        public double? PayoffRatio { get; set; }

        public double Expectancy { get; set; }

        public int LongTrades { get; set; }

        public double LongProfitAndLoss { get; set; }

        public int ShortTrades { get; set; }

        public double ShortProfitAndLoss { get; set; }

        public int AverageHoldTimeInMinutes { get; set; }

        public double MaxDrawdown { get; set; }
    }
}
