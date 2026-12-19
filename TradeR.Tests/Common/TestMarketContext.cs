using TradeR.Services.Models.Market;

namespace TradeR.Tests.Common
{
    internal class TestMarketContext : IMarketContext
    {
        public double Fee => 0.004;
    }
}
