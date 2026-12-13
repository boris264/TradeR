using System;
using System.Collections.Generic;

namespace TradeR.SharedKernel.Common
{
    public static class StandardDeviationCalculator
    {
        public static double Calculate(IEnumerable<double> values, double averagePrice)
        {
            double standardDeviation = 0;

            int i = 0;
            foreach (var item in values)
            {
                standardDeviation += Math.Pow(item - averagePrice, 2);
                i++;
            }

            return Math.Sqrt(standardDeviation / i);
        }
    }
}
