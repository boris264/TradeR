using TradeR.Services.Models.Candles;
using TradeR.Services.Models.Signals;
using TradeR.Services.Strategies.Enums;
using TradeR.SharedKernel.Enums;
using TradeR.SharedKernel.Indicators.Momentum;
using TradeR.SharedKernel.Indicators.Volatility;
using TradeR.SharedKernel.Models;

namespace TradeR.Services.Strategies
{
    public sealed class BollingerBandsAndRsiMeanReversion : Strategy
    {
        private readonly BollingerBands bollingerBands;
        private readonly RelativeStrengthIndex rsi;
        private readonly AverageTrueRange atr;

        private OhlcvtCandle? previousCandle;

        public override string Name => "Bollinger Bands + RSI Mean Reversion";

        public override int CandlesToPreload => 200;

        public BollingerBandsAndRsiMeanReversion()
        {
            bollingerBands = new BollingerBands();
            rsi = new RelativeStrengthIndex();
            atr = new AverageTrueRange();
        }

        public override Signal? Next(OhlcvtCandle candle)
        {
            var bollingerBand = bollingerBands.Add(candle.Close);
            var rsiValue = rsi.Add(candle.Close);

            if (previousCandle == null)
            {
                previousCandle = candle;

                return null;
            }

            var atrValue = atr.Add(candle.High, previousCandle.Close, candle.Low);

            if (bollingerBand == null || rsiValue == null || atrValue == null)
            {
                return null;
            }

            Signal? signal;
            if (state == StrategyState.Idle)
            {
                signal = HandleEntrySignal(candle, bollingerBand.Value, rsiValue.Value, atrValue.Value);
            }
            else
            {
                signal = HandleExitSignal(candle, bollingerBand.Value);
            }

            previousCandle = candle;

            return signal;
        }

        private EntrySignal? HandleEntrySignal(
            OhlcvtCandle candle,
            BollingerBand bollingerBand,
            double rsiValue,
            double atrValue)
        {
            if (candle.Close <= bollingerBand.LowerBand && rsiValue <= RelativeStrengthIndex.RsiOversold)
            {
                var stopLossPrice = candle.Close - 2 * atrValue;
                return new EntrySignal()
                {
                    Reason = "Price closed below lower band and RSI is oversold",
                    Direction = PositionDirection.Long,
                    StopLossPrice = stopLossPrice,
                };
            }
            else if (candle.Close >= bollingerBand.UpperBand && rsiValue >= RelativeStrengthIndex.RsiOverbought)
            {
                var stopLossPrice = candle.Close + 2 * atrValue;
                return new EntrySignal()
                {
                    Reason = "Price closed above lower band and RSI is overbought",
                    Direction = PositionDirection.Short,
                    StopLossPrice = stopLossPrice
                };
            }

            return null;
        }

        private ExitSignal? HandleExitSignal(OhlcvtCandle candle, BollingerBand bollingerBand)
        {
            if (state == StrategyState.LongPositionOpened && candle.Close >= bollingerBand.UpperBand)
            {
                return new ExitSignal()
                {
                    Reason = "Candle closed above the middle band"
                };
            }
            else if (state == StrategyState.ShortPositionOpened && candle.Close <= bollingerBand.LowerBand)
            {
                return new ExitSignal()
                {
                    Reason = "Candle closed below the middle band"
                };
            }

            return null;
        }
    }
}
