using TradeR.Services.Models.Candles;
using TradeR.Services.Models.Signals;
using TradeR.Services.Strategies.Enums;
using TradeR.SharedKernel.Enums;
using TradeR.SharedKernel.Indicators.Momentum;
using TradeR.SharedKernel.Indicators.Trend;

namespace TradeR.Services.Strategies
{
    public sealed class ConnorsRsiTwo : Strategy
    {
        private const int rsiCloseLongEntryThreshold = 2;
        private const int rsiCloseLongExitThreshold = 65;

        private const int rsiCloseShortEntryThreshold = 95;
        private const int rsiCloseShortExitThreshold = 25;

        private readonly SimpleMovingAverage sma;
        private readonly SimpleMovingAverage fiveSma;
        private readonly RelativeStrengthIndex rsi;

        public override string Name => "Larry Connors RSI 2";

        public override int CandlesToPreload => 1200;

        public ConnorsRsiTwo()
        {
            sma = SimpleMovingAverage.Create(period: 200).Value;
            fiveSma = SimpleMovingAverage.Create(period: 5).Value;
            rsi = new RelativeStrengthIndex(period: 2);
        }

        public override Signal? Next(OhlcvtCandle candle)
        {
            var smaValue = sma.Add(candle.Close);
            var rsiValue = rsi.Add(candle.Close);
            var fiveSmaValue = fiveSma.Add(candle.Close);

            if (smaValue == null || rsiValue == null || fiveSmaValue == null)
            {
                return null;
            }

            Signal? signal;
            if (state == StrategyState.Idle)
            {
                signal = HandleEntrySignal(candle, smaValue.Value, rsiValue.Value);
            }
            else
            {
                signal = HandleExitSignal(candle, rsiValue.Value, fiveSmaValue.Value);
            }

            return signal;
        }

        private static EntrySignal? HandleEntrySignal(OhlcvtCandle candle, double smaValue, double rsiValue)
        {
            if (candle.Close > smaValue && rsiValue < rsiCloseLongEntryThreshold)
            {
                return new EntrySignal()
                {
                    Reason = $"Candle closed above 200 SMA and RSI is below the threshold of {rsiCloseLongEntryThreshold}",
                    Direction = PositionDirection.Long,
                };
            }
            else if (candle.Close < smaValue && rsiValue > rsiCloseShortEntryThreshold)
            {
                return new EntrySignal()
                {
                    Reason = $"Candle closed below 200 SMA and RSI is below the threshold of {rsiCloseShortEntryThreshold}",
                    Direction = PositionDirection.Short,
                };
            }

            return null;
        }

        private ExitSignal? HandleExitSignal(OhlcvtCandle candle, double rsiValue, double fiveSmaValue)
        {
            if (state == StrategyState.LongPositionOpened &&
                candle.Close > fiveSmaValue)
            {
                return new ExitSignal()
                {
                    Reason = $"RSI is above the threshold for closing a long position of {rsiCloseLongExitThreshold}"
                };
            }
            else if (state == StrategyState.ShortPositionOpened &&
                    candle.Close < fiveSmaValue)
            {
                return new ExitSignal()
                {
                    Reason = $"RSI is below the threshold for closing a short position of {rsiCloseShortExitThreshold}"
                };
            }

            return null;
        }
    }
}
