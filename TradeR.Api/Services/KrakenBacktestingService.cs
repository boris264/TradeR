using TradeR.Api.Mappings;
using TradeR.Api.Services.Interfaces;
using TradeR.Infrastructure.Configurations.Kraken;
using TradeR.Services.Backtesting.Interfaces;
using TradeR.Services.Interfaces;
using TradeR.Services.Models.Backtesting;
using TradeR.SharedKernel.Results;

namespace TradeR.Api.Services
{
    public class KrakenBacktestingService : IKrakenBacktestingService
    {
        private readonly ILogger<KrakenBacktestingService> logger;
        private readonly IBacktestRunner<KrakenMarketContext> backtestRunner;
        private readonly IBacktestsRepository backtestsRepository;

        public KrakenBacktestingService(
            IBacktestRunner<KrakenMarketContext> backtestRunner,
            IBacktestsRepository backtestsRepository,
            ILogger<KrakenBacktestingService> logger)
        {
            this.backtestRunner = backtestRunner;
            this.backtestsRepository = backtestsRepository;
            this.logger = logger;
        }

        public async Task<Result<Guid>> RunAsync(
            StartBacktestRequest request,
            CancellationToken cancellationToken = default)
        {
            request.From = DateTime.SpecifyKind(request.From, DateTimeKind.Utc);
            request.To = DateTime.SpecifyKind(request.To, DateTimeKind.Utc);

            var runResult = await backtestRunner.RunAsync(
                [request],
                cancellationToken);

            if (runResult.IsFailure)
            {
                logger.LogError("Failed to run Kraken Backtest, error: {Error}", runResult.Error);

                return Result.Failure<Guid>(runResult.Error);
            }

            var backtestResult = runResult.Value[0];

            if (backtestResult.Trades.IsFailure)
            {
                logger.LogError("Failed to run Kraken Backtest, error: {Error}", backtestResult.Trades.Error);

                return Result.Failure<Guid>(backtestResult.Trades.Error);
            }

            var backtest = backtestResult.ToBacktest();
            var backtestsSaveResult = await backtestsRepository.CreateAsync(backtest, cancellationToken);

            if (backtestsSaveResult.IsFailure)
            {
                logger.LogError("Failed to save generated backtest, error: {Error}", backtestsSaveResult.Error);

                return Result.Failure<Guid>(backtestsSaveResult.Error);
            }

            return backtestsSaveResult;
        }
    }
}
