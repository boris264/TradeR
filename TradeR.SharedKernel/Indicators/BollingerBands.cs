using System;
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

            double standardDeviation = 0;
            foreach (var item in window)
            {
                standardDeviation += Math.Pow(item - average, 2);
            }

            standardDeviation = Math.Sqrt(standardDeviation / window.Capacity);

            return new Models.BollingerBands(
                Middle: average,
                UpperBand: average + deviationsAmount * standardDeviation,
                LowerBand: average - deviationsAmount * standardDeviation);
        }
    }
}
