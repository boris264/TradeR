using TradeR.Services.Models.Candles;
using TradeR.Services.Models.Signals;
using TradeR.Services.Strategies.Enums;
using TradeR.SharedKernel.Common;
using TradeR.SharedKernel.DataStructures;
using TradeR.SharedKernel.Enums;
using TradeR.SharedKernel.Indicators.Trend;

namespace TradeR.Services.Strategies
{
    public sealed class ZScoreReversion : Strategy
    {
        private const double zScoreOverbought = 2.0;
        private const double zScoreOversold = -2.0;

        private readonly RingBuffer<double> standardDeviationValues;
        private readonly SimpleMovingAverage sma;

        public override string Name => "Z-Score Mean Reversion";

        public override int CandlesToPreload => 200;

        public ZScoreReversion()
        {
            sma = SimpleMovingAverage.Create(20).Value;
            standardDeviationValues = new RingBuffer<double>(14);
        }

        public override Signal? Next(OhlcvtCandle candle)
        {
            var smaValue = sma.Add(candle.Close);
            standardDeviationValues.Add(candle.Close);

            if (smaValue == null || !standardDeviationValues.IsFull)
            {
                return null;
            }

            var deviation = StandardDeviationCalculator.Calculate(standardDeviationValues, smaValue.Value);
            var zScore = ((candle.Close - smaValue) / deviation) ?? 0;

            Signal? signal;
            if (state == StrategyState.Idle)
            {
                signal = HandleEntrySignal(zScore);
            }
            else
            {
                signal = HandleExitSignal(candle, smaValue.Value);
            }

            return signal;
        }

        private static EntrySignal? HandleEntrySignal(double zScore)
        {
            if (zScore >= zScoreOverbought)
            {
                return new EntrySignal()
                {
                    Reason = "Z-Score is overbought",
                    Direction = PositionDirection.Short
                };
            }
            else if (zScore <= zScoreOversold)
            {
                return new EntrySignal()
                {
                    Reason = "Z-Score is oversold",
                    Direction = PositionDirection.Long
                };
            }

            return null;
        }

        private ExitSignal? HandleExitSignal(OhlcvtCandle candle, double smaValue)
        {
            if (state == StrategyState.LongPositionOpened && candle.Close >= smaValue)
            {
                return new ExitSignal()
                {
                    Reason = "Candle crossed above the SMA"
                };
            }
            else if (state == StrategyState.ShortPositionOpened && candle.Close <= smaValue)
            {
                return new ExitSignal()
                {
                    Reason = "Candle crossed below the SMA"
                };
            }

            return null;
        }
    }
}
