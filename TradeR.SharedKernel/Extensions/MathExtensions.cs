using System;

namespace TradeR.SharedKernel.Extensions
{
    public static class MathExtensions
    {
        extension(Math)
        {
            public static double Max(params double[] values)
            {
                double max = double.MinValue;
                for (int i = 0; i < values.Length; i++)
                {
                    if (values[i] > max)
                    {
                        max = values[i];
                    }
                }

                return max;
            }
        }
    }
}
