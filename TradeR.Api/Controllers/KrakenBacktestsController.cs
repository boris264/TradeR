using Microsoft.AspNetCore.Mvc;
using TradeR.Infrastructure.Configurations.Kraken;
using TradeR.Infrastructure.Repositories.Interfaces;
using TradeR.Services.Backtesting.Interfaces;

namespace TradeR.Api.Controllers
{
    [Route("api/kraken-backtests")]
    [ApiController]
    public class KrakenBacktestsController : ControllerBase
    {
        private readonly IBacktestingService<KrakenMarketContext> backtestingService;
        private readonly IBacktestsRepository backtestsRepository;

        public KrakenBacktestsController(
            IBacktestsRepository backtestsRepository,
            IBacktestingService<KrakenMarketContext> backtestingService)
        {
            this.backtestsRepository = backtestsRepository;
            this.backtestingService = backtestingService;
        }

        [HttpPost]
        public async Task<IActionResult> StartAsync()
        {
            return Ok();
        }
    }
}
