using System;
using TradeR.SharedKernel.Extensions;
using TradeR.SharedKernel.Indicators.Trend;

namespace TradeR.SharedKernel.Indicators.Volatility
{
    public sealed class AverageTrueRange
    {
        private readonly SimpleMovingAverage sma;

        private readonly int period;
        private double? previousAtr;

        public AverageTrueRange(int period = 14)
        {
            this.period = period;

            sma = SimpleMovingAverage.Create(period).Value;
        }

        public double? Add(double high, double previousClose, double low)
        {
            var todayHighMinusLow = high - low;
            var absoluteHighMinusClose = Math.Abs(high - previousClose);
            var absoluteLowMinusClose = Math.Abs(low - previousClose);

            var trueRange = Math.Max(todayHighMinusLow, absoluteHighMinusClose, absoluteLowMinusClose);

            var smaValue = sma.Add(trueRange);

            if (smaValue == null || previousAtr == null)
            {
                previousAtr = smaValue;

                return null;
            }

            var currentAtr = (previousAtr * (period - 1) + trueRange) / period;
            previousAtr = currentAtr;

            return currentAtr;
        }
    }
}
