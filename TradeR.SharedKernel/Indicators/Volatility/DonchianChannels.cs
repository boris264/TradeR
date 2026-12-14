using System;
using TradeR.SharedKernel.DataStructures;
using TradeR.SharedKernel.Models;

namespace TradeR.SharedKernel.Indicators.Volatility
{
    /// <summary>
    /// Donchian channels: the highest high and the lowest low of the last <c>period</c> candles, and the middle between them.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Add candles one at a time with <see cref="Add"/>.
    /// </para>
    /// <code>
    /// DonchianChannels donchian20 = new DonchianChannels(20);
    /// foreach (OhlcvtCandle candle in candles)
    /// {
    ///     if (donchian20.Add(candle.High, candle.Low) is DonchianChannel channel) { /* use channel */ }
    /// }
    /// </code>
    /// </remarks>
    public sealed class DonchianChannels
    {
        private readonly RingBuffer<(double high, double low)> window;

        private double highChannel = double.MinValue;
        private double lowChannel = double.MaxValue;

        public DonchianChannels(int period = 20)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(period);

            window = new RingBuffer<(double, double)>(period);
        }

        /// <summary>
        /// Adds a candle and returns the channel over the last <c>period</c> candles, or <c>null</c> until
        /// <c>period</c> candles have been added.
        /// </summary>
        /// <param name="high">The candle's high.</param>
        /// <param name="low">The candle's low.</param>
        public DonchianChannel? Add(double high, double low)
        {
            if (high < low)
            {
                throw new ArgumentException("High cannot be less than low!", nameof(high));
            }

            _ = window.Add((high, low), out (double high, double low) discarded);

            if (!window.IsFull)
            {
                return null;
            }

            if (discarded.high == highChannel)
            {
                highChannel = double.MinValue;
            }

            if (discarded.low == lowChannel)
            {
                lowChannel = double.MaxValue;
            }

            SetChannels();

            return new DonchianChannel(highChannel, lowChannel, (highChannel + lowChannel) / 2);
        }

        private void SetChannels()
        {
            foreach (var (high, low) in window)
            {
                if (high > highChannel)
                {
                    highChannel = high;
                }

                if (low < lowChannel)
                {
                    lowChannel = low;
                }
            }
        }
    }
}
