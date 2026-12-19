using TradeR.Services.Models.Market;

namespace TradeR.Infrastructure.Configurations.Kraken
{
    public sealed class KrakenMarketContext : IMarketContext
    {
        public double Fee { get; } = 0.00035;
    }
}
