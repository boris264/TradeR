using System;
using TradeR.SharedKernel.DataStructures;
using TradeR.SharedKernel.Models;

namespace TradeR.SharedKernel.Indicators
{
    public sealed class DonchianChannels
    {
        private readonly RingBuffer<(double high, double low)> window;

        private double highChannel;
        private double lowChannel;

        public DonchianChannels(int period = 20)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(period);

            window = new RingBuffer<(double, double)>(period);
        }

        public DonchianChannel? Add(double high, double low)
        {
            window.Add((high, low));

            if (!window.IsFull)
            {
                return null;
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
