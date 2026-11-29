namespace TradeR.SharedKernel.Common
{
    public static class RiskRewardCalculator
    {
        /// <summary>
        /// Calculates a take profit that's <paramref name="reward"/> times the stop loss's distance from the price, on
        /// the other side of the price.
        /// </summary>
        /// <param name="stopLossPrice">The stop loss price.</param>
        /// <param name="price">
        /// The price the distance is measured from, e.g. the entry price or the signal candle's close.
        /// </param>
        /// <param name="reward">
        /// How many times the risk the take profit is: 1 means 1:1, 2 means 1:2. Defaults to 1.
        /// </param>
        /// <returns>The take profit price.</returns>
        public static double CalculateTakeProfitFromStopLoss(
            double stopLossPrice,
            double price,
            int reward = 1)
        {
            return price + ((price - stopLossPrice) * reward);
        }
    }
}
