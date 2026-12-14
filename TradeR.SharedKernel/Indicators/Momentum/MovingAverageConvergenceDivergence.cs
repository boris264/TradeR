using System;
using TradeR.SharedKernel.Indicators.Trend;
using TradeR.SharedKernel.Models;

namespace TradeR.SharedKernel.Indicators.Momentum
{
    /// <summary>
    /// Moving average convergence divergence (MACD): the MACD line is the short EMA minus the long EMA of the closes,
    /// and the signal line is an EMA of the MACD line.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Add closes one at a time with <see cref="Add"/>. Each result only uses the closes up to and including the one
    /// just added. A positive MACD line means the short EMA is above the long one, and the MACD line crossing the
    /// signal line is the usual trigger.
    /// </para>
    /// <para>
    /// Results start once the long EMA has warmed up and the signal line has averaged <c>signalEmaPeriod</c> MACD values:
    /// after <c>longEmaPeriod + signalEmaPeriod - 1</c> closes. The EMAs depend on where they start (see
    /// <see cref="ExponentialMovingAverage"/>), so start it on enough history before the candles you care about.
    /// </para>
    /// </remarks>
    public sealed class MovingAverageConvergenceDivergence
    {
        private readonly ExponentialMovingAverage shortEma;
        private readonly ExponentialMovingAverage longEma;
        private readonly ExponentialMovingAverage signalEma;

        /// <param name="shortEmaPeriod">Period of the faster EMA.</param>
        /// <param name="longEmaPeriod">Period of the slower EMA.</param>
        /// <param name="signalEmaPeriod">Period of the EMA applied to the MACD line.</param>
        /// <exception cref="InvalidOperationException">A period is zero or negative.</exception>
        public MovingAverageConvergenceDivergence(
            int shortEmaPeriod = 12,
            int longEmaPeriod = 26,
            int signalEmaPeriod = 9)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(shortEmaPeriod);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(longEmaPeriod);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(signalEmaPeriod);

            shortEma = ExponentialMovingAverage.Create(period: shortEmaPeriod).Value;
            longEma = ExponentialMovingAverage.Create(period: longEmaPeriod).Value;
            signalEma = ExponentialMovingAverage.Create(period: signalEmaPeriod).Value;
        }

        /// <summary>
        /// Adds the next close and returns the MACD and signal lines, or <c>null</c> until both have values.
        /// </summary>
        /// <param name="closePrice">The candle's close.</param>
        public Macd? Add(double closePrice)
        {
            var shortEmaValue = shortEma.Add(closePrice);
            var longEmaValue = longEma.Add(closePrice);

            if (shortEmaValue == null || longEmaValue == null)
            {
                return null;
            }

            var macdValue = shortEmaValue.Value - longEmaValue.Value;
            var signalEmaValue = signalEma.Add(macdValue);

            if (signalEmaValue == null)
            {
                return null;
            }

            return new Macd(
                MacdLine: macdValue,
                SignalLine: signalEmaValue.Value,
                Histogram: macdValue - signalEmaValue.Value);
        }
    }
}
