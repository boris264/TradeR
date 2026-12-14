using Microsoft.Extensions.Logging;
using TradeR.Services.Models.Candles;
using TradeR.Services.Models.Signals;
using TradeR.Services.Strategies.Enums;
using TradeR.SharedKernel.Enums;
using TradeR.SharedKernel.Indicators.Momentum;
using TradeR.SharedKernel.Indicators.Trend;

namespace TradeR.Services.Strategies
{
    public class TripleRsi : Strategy
    {
        private readonly RelativeStrengthIndex rsi;
        private readonly SimpleMovingAverage sma;

        private int lastThreeRsiValuesIndex = 0;
        private readonly double[] lastThreeRsiValues = new double[3];
        private readonly ILogger<TripleRsi> logger;

        public override string Name => "Triple RSI";

        public override int CandlesToPreload => 1200;

        public TripleRsi(ILogger<TripleRsi> logger)
        {
            rsi = new RelativeStrengthIndex(period: 5);
            sma = SimpleMovingAverage.Create(period: 200).Value;

            this.logger = logger;
        }

        public override Signal? Next(OhlcvtCandle candle)
        {
            var rsiValue = rsi.Add(candle.Close);
            var smaValue = sma.Add(candle.Close);

            if (rsiValue == null || smaValue == null)
            {
                // Waiting for indicators to be ready
                return null;
            }

            if (lastThreeRsiValues.Length != 3)
            {
                lastThreeRsiValues[lastThreeRsiValuesIndex++] = rsiValue.Value;
                return null;
            }
            else
            {
                lastThreeRsiValues[0] = lastThreeRsiValues[1];
                lastThreeRsiValues[1] = lastThreeRsiValues[2];
                lastThreeRsiValues[2] = rsiValue.Value;
            }

            logger.LogDebug(
                "Third RSI: {ThirdRsi}, Second RSI: {SecondRsi}, First RSI: {FirstRsi}, SMA: {Sma}, Candle Close: {CandleClose}",
                lastThreeRsiValues[0],
                lastThreeRsiValues[1],
                lastThreeRsiValues[2],
                smaValue,
                candle.Close);

            if (rsiValue < 30)
            {
                if (!HasRsiFallenForThreeStraightDays())
                {
                    return null;
                }

                if (lastThreeRsiValues[0] >= 60)
                {
                    return null;
                }

                if (candle.Close <= smaValue)
                {
                    return null;
                }

                return new EntrySignal()
                {
                    Reason = "Triple RSI condition was met",
                    Direction = PositionDirection.Long,
                };
            }
            else if (rsiValue > 50 && state != StrategyState.Idle)
            {
                return new ExitSignal()
                {
                    Reason = "RSI crossed above 50"
                };
            }

            return null;
        }

        private bool HasRsiFallenForThreeStraightDays()
            => lastThreeRsiValues[0] > lastThreeRsiValues[1] && lastThreeRsiValues[1] > lastThreeRsiValues[2];
    }
}
