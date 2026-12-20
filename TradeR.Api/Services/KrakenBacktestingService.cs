using TradeR.Api.Mappings;
using TradeR.Api.Services.Interfaces;
using TradeR.Infrastructure.Configurations.Kraken;
using TradeR.Infrastructure.Repositories.Interfaces;
using TradeR.Services.Backtesting.Interfaces;
using TradeR.Services.Models.Backtesting;
using TradeR.SharedKernel.Results;

namespace TradeR.Api.Services
{
    public class KrakenBacktestingService : IKrakenBacktestingService
    {
        private readonly ILogger<KrakenBacktestingService> logger;
        private readonly IBacktestingService<KrakenMarketContext> backtestingService;
        private readonly IBacktestsRepository backtestsRepository;

        public KrakenBacktestingService(
            IBacktestingService<KrakenMarketContext> backtestingService,
            IBacktestsRepository backtestsRepository,
            ILogger<KrakenBacktestingService> logger)
        {
            this.backtestingService = backtestingService;
            this.backtestsRepository = backtestsRepository;
            this.logger = logger;
        }

        public async Task<Result<Guid>> RunAsync(
            StartBacktestRequest request,
            CancellationToken cancellationToken = default)
        {
            request.From = DateTime.SpecifyKind(request.From, DateTimeKind.Utc);
            request.To = DateTime.SpecifyKind(request.To, DateTimeKind.Utc);

            var backtestResult = await backtestingService.RunAsync(
                [request],
                cancellationToken);

            if (backtestResult.IsFailure)
            {
                logger.LogError("Failed to run Kraken Backtest, error: {Error}", backtestResult.Error);

                return Result.Failure<Guid>(backtestResult.Error);
            }

            var backtest = backtestResult.Value[0].ToBacktest();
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
