using System;

namespace TradeR.Services.Constants
{
    public static class TimeConstants
    {
        public static readonly TimeOnly CryptoSessionOpen = TimeOnly.MinValue;
        public static readonly TimeOnly CryptoSessionClose = TimeOnly.MaxValue;
    }
}
