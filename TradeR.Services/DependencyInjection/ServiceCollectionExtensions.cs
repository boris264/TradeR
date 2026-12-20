using Microsoft.Extensions.DependencyInjection;
using TradeR.Services.Backtesting;
using TradeR.Services.Backtesting.Interfaces;
using TradeR.Services.Market;
using TradeR.Services.Market.Interfaces;
using TradeR.Services.Strategies;
using TradeR.Services.Strategies.Interfaces;
using TradeR.Services.Validators;

namespace TradeR.Services.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddBacktesting(this IServiceCollection services)
        {
            services.AddScoped(typeof(IBacktestRunner<>), typeof(BacktestRunner<>));
            services.AddScoped<IBacktestsService, BacktestsService>();
            services.AddScoped<BacktestRequestsValidator>();
            services.AddScoped<IMarketDataLoader, MarketDataLoader>();

            services.AddScoped<IStrategy, MockStrategy>();
            services.AddScoped<IStrategy, TwoHundredEmaFollowing>();
            services.AddScoped<IStrategy, EmaVwapCrossAndRsiConfirmation>();
            services.AddScoped<IStrategy, TripleRsi>();
            services.AddScoped<IStrategy, BuyAndHold>();
            services.AddScoped<IStrategy, FiftyAndTwoHundredEmaCross>();
            services.AddScoped<IStrategy, DonchianBreakout>();
            services.AddScoped<IStrategy, ConnorsRsiTwo>();
            services.AddScoped<IStrategy, BollingerBandsAndRsiMeanReversion>();
            services.AddScoped<IStrategy, ZScoreReversion>();
            services.AddScoped<IStrategy, OpeningRangeBreakout>();

            return services;
        }
    }
}
