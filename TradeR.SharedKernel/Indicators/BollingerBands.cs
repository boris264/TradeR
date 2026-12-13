using TradeR.SharedKernel.Common;
using TradeR.SharedKernel.DataStructures;

namespace TradeR.SharedKernel.Indicators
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

        public Models.BollingerBands? Add(double closingPrice)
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

            return new Models.BollingerBands(
                Middle: average,
                UpperBand: average + deviationsAmount * standardDeviation,
                LowerBand: average - deviationsAmount * standardDeviation);
        }
    }
}
