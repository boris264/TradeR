using System;
using TradeR.SharedKernel.Enums;

namespace TradeR.Infrastructure.Models.Db
{
    public class Trade
    {
        public long Id { get; set; }

        public Guid BacktestId { get; set; }

        public PositionDirection Direction { get; set; }

        public double Amount { get; set; }

        public double BoughtAmount { get; set; }

        public string? Currency { get; set; }

        public double OpenPrice { get; set; }

        public double ClosePrice { get; set; }

        public double TotalFees { get; set; }

        public double ProfitAndLoss { get; set; }

        public DateTime OpenTime { get; set; }

        public DateTime CloseTime { get; set; }

        public string EntryReason { get; set; } = string.Empty;

        public string ExitReason { get; set; } = string.Empty;
    }
}
