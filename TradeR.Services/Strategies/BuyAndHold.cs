using TradeR.Services.Models.Candles;
using TradeR.Services.Models.Signals;
using TradeR.SharedKernel.Enums;

namespace TradeR.Services.Strategies
{
    public class BuyAndHold : Strategy
    {
        private bool firstCandle = true;

        public override string Name => "Buy and hold";

        public override int CandlesToPreload => 0;

        public override Signal? Next(OhlcvtCandle candle)
        {
            if (firstCandle)
            {
                firstCandle = false;

                return new EntrySignal()
                {
                    Reason = "Buy at the first candle",
                    Direction = PositionDirection.Long
                };
            }

            return null;
        }
    }
}
