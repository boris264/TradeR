using Microsoft.AspNetCore.Mvc;
using TradeR.Api.Services.Interfaces;
using TradeR.Services.Models.Backtesting;

namespace TradeR.Api.Controllers
{
    [Route("api/kraken-backtests")]
    [ApiController]
    public class KrakenBacktestsController : ControllerBase
    {
        private readonly IKrakenBacktestingService krakenBacktestingService;

        public KrakenBacktestsController(
            IKrakenBacktestingService krakenBacktestingService)
        {
            this.krakenBacktestingService = krakenBacktestingService;
        }

        [HttpPost]
        public async Task<IActionResult> RunAsync(
            StartBacktestRequest request)
        {
            var result = await krakenBacktestingService.RunAsync(request, HttpContext.RequestAborted);

            if (result.IsFailure)
            {
                return BadRequest(result);
            }

            return Ok(result.Value);
        }
    }
}
