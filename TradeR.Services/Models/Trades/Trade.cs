using System;
using System.Text.Json.Serialization;
using TradeR.SharedKernel.Enums;

namespace TradeR.Services.Models.Trades
{
    public class Trade
    {
        [JsonConverter(typeof(JsonStringEnumConverter<PositionDirection>))]
        public PositionDirection Position { get; set; }

        public double Amount { get; set; }

        public double BoughtAmount { get; set; }

        public string? Currency { get; set; }

        public double OpenPrice { get; set; }

        public double ClosePrice { get; set; }

        public double Fees { get; set; }

        public double PnL { get; set; }

        public DateTime OpenTime { get; set; }

        public DateTime CloseTime { get; set; }

        public string EntryReason { get; set; } = string.Empty;

        public string ExitReason { get; set; } = string.Empty;
    }
}
