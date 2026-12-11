using System;
using TradeR.SharedKernel.Models;

namespace TradeR.SharedKernel.Indicators
{
    public sealed class DonchianChannels
    {
        private readonly double[] window;
        private readonly int period;
        private long count;

        public DonchianChannels(int period = 20)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(period);

            this.period = period;
            window = new double[period];
        }

        public DonchianChannel? Add(double high, double low)
        {
            return null;
        }
    }
}
