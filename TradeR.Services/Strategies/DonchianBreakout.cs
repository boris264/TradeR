using TradeR.Services.Models.Candles;
using TradeR.Services.Models.Signals;
using TradeR.Services.Strategies.Enums;
using TradeR.SharedKernel.Common;
using TradeR.SharedKernel.Enums;
using TradeR.SharedKernel.Indicators.Volatility;
using TradeR.SharedKernel.Models;

namespace TradeR.Services.Strategies
{
    public class DonchianBreakout : Strategy
    {
        private readonly DonchianChannels donchianChannels;

        private DonchianChannel? previousChannels;

        private readonly RiskReward riskReward = new RiskReward(1, 2);

        public override string Name => "Donchian Channels Breakout";

        // Default periods of the Donchian Channels indicator
        public override int CandlesToPreload => 20;

        public DonchianBreakout()
        {
            donchianChannels = new DonchianChannels(period: 20);
        }

        public override Signal? Next(OhlcvtCandle candle)
        {
            var channels = donchianChannels.Add(candle.High, candle.Low);

            if (channels == null)
            {
                return null;
            }

            Signal? signal = null;
            if (state == StrategyState.Idle && previousChannels != null)
            {
                if (candle.Close > previousChannels.Value.High)
                {
                    var stopLoss = previousChannels.Value.Low * (1 + 0.003);
                    var takeProfit = RiskRewardCalculator.CalculateTakeProfitFromStopLoss(
                        stopLoss,
                        candle.Close,
                        riskReward.Reward);

                    signal = new EntrySignal()
                    {
                        Reason = "Candle Close broke above the High channel for the period",
                        Direction = PositionDirection.Long,
                        StopLossPrice = stopLoss,
                        TakeProfitPrice = takeProfit
                    };
                }
                else if (candle.Close < previousChannels.Value.Low)
                {
                    var stopLoss = previousChannels.Value.High * (1 + 0.003);
                    var takeProfit = RiskRewardCalculator.CalculateTakeProfitFromStopLoss(
                        stopLoss,
                        candle.Close,
                        riskReward.Reward);

                    signal = new EntrySignal()
                    {
                        Reason = "Candle Close broke below the Low channel for the period",
                        Direction = PositionDirection.Short,
                        StopLossPrice = stopLoss,
                        TakeProfitPrice = takeProfit
                    };
                }
            }

            previousChannels = channels;

            return signal;
        }
    }
}
