using Microsoft.AspNetCore.Mvc;
using TradeR.Infrastructure.Models.Db;
using TradeR.Infrastructure.Repositories.Interfaces;
using TradeR.Services.Models.Market;
using TradeR.SharedKernel.Enums;

namespace TradeR.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BacktestsController : ControllerBase
    {
        private readonly IBacktestsRepository backtestsRepository;

        public BacktestsController(
            IBacktestsRepository backtestsRepository)
        {
            this.backtestsRepository = backtestsRepository;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync()
        {
            var testBacktest = new Backtest()
            {
                Instrument = "test",
                StrategyName = "test",
                IntervalMinutes = MarketInterval.FifteenMinutes,
                From = DateTime.Now,
                To = DateTime.Now,
                InitialBalance = 10000,
                RiskSize = 1,
                Trades = new List<Trade>()
                {
                    new Trade()
                    {
                        Direction = PositionDirection.Long,
                        Amount = 1,
                        BoughtAmount = 100,
                        OpenPrice = 100,
                        ClosePrice = 200,
                        TotalFees = 2,
                        ProfitAndLoss = 0,
                        OpenTime = DateTime.Now,
                        CloseTime = DateTime.Now,
                        EntryReason = "test",
                        ExitReason = "test 2",
                    }
                }
            };

            var result = await backtestsRepository.CreateAsync(testBacktest);

            return Ok(result);
        }
    }
}
