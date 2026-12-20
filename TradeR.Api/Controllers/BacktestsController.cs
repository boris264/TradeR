using Microsoft.AspNetCore.Mvc;
using TradeR.Services.Backtesting.Interfaces;
using TradeR.Services.Errors;
using TradeR.Services.Models.Backtesting;

namespace TradeR.Api.Controllers
{
    [Route("api/backtests")]
    [ApiController]
    public class BacktestsController : ControllerBase
    {
        private readonly IBacktestsService backtestsService;

        public BacktestsController(IBacktestsService backtestsService)
        {
            this.backtestsService = backtestsService;
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType<BacktestInformation>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetInformationAsync(Guid id)
        {
            var result = await backtestsService.GetInformationAsync(id, HttpContext.RequestAborted);

            if (result.IsFailure)
            {
                return result.Error is ServiceError { Type: ErrorType.NotFound }
                    ? NotFound(result)
                    : BadRequest(result);
            }

            return Ok(result.Value);
        }

        [HttpGet("{id:guid}/metrics")]
        [ProducesResponseType<BacktestMetrics>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMetricsAsync(Guid id)
        {
            var result = await backtestsService.GetMetricsAsync(id, HttpContext.RequestAborted);

            if (result.IsFailure)
            {
                return result.Error is ServiceError { Type: ErrorType.NotFound }
                    ? NotFound(result)
                    : BadRequest(result);
            }

            return Ok(result.Value);
        }
    }
}
