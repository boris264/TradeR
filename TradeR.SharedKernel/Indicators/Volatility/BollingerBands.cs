using TradeR.SharedKernel.Common;
using TradeR.SharedKernel.DataStructures;
using TradeR.SharedKernel.Models;

namespace TradeR.SharedKernel.Indicators.Volatility
{
    public sealed class BollingerBands
    {
        private readonly RingBuffer<double> window;

        private readonly int deviationsAmount;
        private double sum = 0;

        public BollingerBands(int period = 20, int deviationsAmount = 2)
        {
            window = new RingBuffer<double>(period);
            this.deviationsAmount = deviationsAmount;
        }

        public BollingerBand? Add(double closingPrice)
        {
            sum += closingPrice;
            var didDiscard = window.Add(closingPrice, out var discarded);

            if (!window.IsFull)
            {
                return null;
            }

            if (didDiscard)
            {
                sum -= discarded;
            }

            var average = sum / window.Capacity;
            var standardDeviation = StandardDeviationCalculator.Calculate(window, average);

            return new BollingerBand(
                Middle: average,
                UpperBand: average + deviationsAmount * standardDeviation,
                LowerBand: average - deviationsAmount * standardDeviation);
        }
    }
}
