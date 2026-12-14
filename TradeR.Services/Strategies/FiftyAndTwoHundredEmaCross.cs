using TradeR.Services.Models.Candles;
using TradeR.Services.Models.Signals;
using TradeR.Services.Strategies.Enums;
using TradeR.SharedKernel.Enums;
using TradeR.SharedKernel.Indicators.Trend;

namespace TradeR.Services.Strategies
{
    public class FiftyAndTwoHundredEmaCross : Strategy
    {
        private readonly ExponentialMovingAverage fiftyEma;
        private readonly ExponentialMovingAverage twoHundredEma;

        private double previousFiftyEmaValue = 0;
        private double previousTwoHundredEmaValue = 0;

        public override string Name => "50 and 200 EMA Cross";

        public override int CandlesToPreload => 1200;

        public FiftyAndTwoHundredEmaCross()
        {
            fiftyEma = ExponentialMovingAverage.Create(period: 50).Value;
            twoHundredEma = ExponentialMovingAverage.Create(period: 200).Value;
        }

        public override Signal? Next(OhlcvtCandle candle)
        {
            var fiftyEmaValue = fiftyEma.Add(candle.Close);
            var twoHundredEmaValue = twoHundredEma.Add(candle.Close);

            if (fiftyEmaValue == null || twoHundredEmaValue == null)
            {
                return null;
            }

            if (previousFiftyEmaValue == 0 && previousTwoHundredEmaValue == 0)
            {
                previousFiftyEmaValue = fiftyEmaValue.Value;
                previousTwoHundredEmaValue = twoHundredEmaValue.Value;

                return null;
            }

            Signal? signal;
            if (state == StrategyState.Idle)
            {
                signal = HandleEntry(fiftyEmaValue.Value, twoHundredEmaValue.Value);
            }
            else
            {
                signal = HandleExit(fiftyEmaValue.Value, twoHundredEmaValue.Value);
            }

            previousFiftyEmaValue = fiftyEmaValue.Value;
            previousTwoHundredEmaValue = twoHundredEmaValue.Value;

            return signal;
        }

        private EntrySignal? HandleEntry(
            double currentFiftyEma,
            double currentTwoHundredEma)
        {
            if (previousFiftyEmaValue <= previousTwoHundredEmaValue &&
                currentFiftyEma > currentTwoHundredEma)
            {
                return new EntrySignal()
                {
                    Reason = "50 EMA crossed above 200 EMA",
                    Direction = PositionDirection.Long,
                };
            }
            else if (previousFiftyEmaValue >= previousTwoHundredEmaValue &&
                     currentFiftyEma < currentTwoHundredEma)
            {
                return new EntrySignal()
                {
                    Reason = "50 EMA crossed below 200 EMA",
                    Direction = PositionDirection.Short,
                };
            }

            return null;
        }

        private ExitSignal? HandleExit(
            double currentFiftyEma,
            double currentTwoHundredEma)
        {
            if (state == StrategyState.LongPositionOpened &&
                previousFiftyEmaValue >= previousTwoHundredEmaValue &&
                currentFiftyEma < currentTwoHundredEma)
            {

                return new ExitSignal()
                {
                    Reason = "50 EMA crossed below 200 EMA",
                };
            }
            else if (state == StrategyState.ShortPositionOpened &&
                     previousFiftyEmaValue <= previousTwoHundredEmaValue &&
                     currentFiftyEma > currentTwoHundredEma)
            {
                return new ExitSignal()
                {
                    Reason = "50 EMA crossed above 200 EMA",
                };
            }

            return null;
        }
    }
}
