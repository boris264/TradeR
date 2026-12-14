using System.Linq;
using TradeR.SharedKernel.DataStructures;

namespace TradeR.SharedKernel.Indicators.Momentum
{
    /// <summary>
    /// Rate of change (ROC): how much the close has moved, in percent, compared with the close <c>period</c> candles ago.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Add closes one at a time with <see cref="Add"/>. Each result only uses the close just added and the one
    /// <c>period</c> candles before it, so it can't look ahead. A positive value means the price is higher than it was
    /// <c>period</c> candles ago, a negative value means it's lower.
    /// </para>
    /// </remarks>
    public sealed class RateOfChange
    {
        private readonly RingBuffer<double> window;

        /// <param name="period">How many candles back the close is compared with.</param>
        public RateOfChange(int period = 14)
        {
            // We need period + 1 slots to compare the current price with the price N periods ago
            window = new RingBuffer<double>(period + 1);
        }

        /// <summary>
        /// Adds the next close and returns <c>(close - close period candles ago) / close period candles ago × 100</c>.
        /// </summary>
        /// <param name="closingPrice">The candle's close.</param>
        /// <returns>
        /// The rate of change in percent; <c>null</c> until <c>period + 1</c> closes have been added, or when the close
        /// <c>period</c> candles ago is 0 and the current one isn't; 0 when both are 0.
        /// </returns>
        public double? Add(double closingPrice)
        {
            window.Add(closingPrice);

            if (!window.IsFull)
            {
                return null;
            }

            var closingPriceAtStartOfPeriod = window.FirstOrDefault();

            if (closingPriceAtStartOfPeriod == 0 && closingPrice == 0)
            {
                // 0 change in price, return early to avoid returning NaN because of dividing 2 doubles
                // that are 0
                return 0;
            }
            else if (closingPriceAtStartOfPeriod == 0)
            {
                // Closing price is 0, so we return null because a valid rate of change cannot be calculated
                // when starting value is 0
                return null;
            }

            return (closingPrice - closingPriceAtStartOfPeriod) / closingPriceAtStartOfPeriod * 100;
        }
    }
}
