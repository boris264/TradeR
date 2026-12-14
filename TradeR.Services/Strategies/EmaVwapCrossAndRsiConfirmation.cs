using System;
using TradeR.Services.Constants;
using TradeR.Services.Models.Candles;
using TradeR.Services.Models.Signals;
using TradeR.Services.Strategies.Enums;
using TradeR.SharedKernel.Common;
using TradeR.SharedKernel.Enums;
using TradeR.SharedKernel.Indicators.Momentum;
using TradeR.SharedKernel.Indicators.Trend;
using TradeR.SharedKernel.Indicators.Volume;
using TradeR.SharedKernel.Models;

namespace TradeR.Services.Strategies
{
    public sealed class EmaVwapCrossAndRsiConfirmation : Strategy
    {
        private readonly ExponentialMovingAverage ema;
        private readonly VolumeWeightedAveragePrice vwap;
        private readonly RelativeStrengthIndex rsi;

        private double previousEma = 0;
        private double previousVwap = 0;
        private OhlcvtCandle? previousCandle;
        private readonly RiskReward riskReward = new RiskReward(1, 2);

        public override string Name => "9 EMA + VWAP Cross with RSI confirmation";

        // 100 for the EMA calculation error margin to dissapear and to make sure the
        // VWAP for the session is already calculated and the RSI is calculated as well
        public override int CandlesToPreload => 100;

        public EmaVwapCrossAndRsiConfirmation()
        {
            ema = ExponentialMovingAverage.Create(9).Value;
            vwap = VolumeWeightedAveragePrice.Create(
                TimeConstants.CryptoSessionOpen,
                TimeConstants.CryptoSessionClose,
                AnchorPoint.Session).Value;
            rsi = new RelativeStrengthIndex();
        }

        public override Signal? Next(OhlcvtCandle candle)
        {
            var candleDateTimeInUtc = DateTime.SpecifyKind(
                DateTimeOffset.FromUnixTimeSeconds(
                    candle.Timestamp).Date.ToUniversalTime(),
                    DateTimeKind.Utc);

            var emaValue = ema.Add(candle.Close);
            var vwapValue = vwap.Add(candle.Close, candle.High, candle.Low, candle.Volume, candleDateTimeInUtc);
            var rsiValue = rsi.Add(candle.Close);

            if (emaValue == null || vwapValue == 0 || rsiValue == null)
            {
                return null;
            }

            var candleTime = TimeOnly.FromDateTime(candleDateTimeInUtc);
            if (candleTime < TimeConstants.CryptoSessionOpen || candleTime >= TimeConstants.CryptoSessionClose)
            {
                // We are outside session, returned VWAP value will be from the previous session,
                // so we skip the candles and don't generate a signal
                return null;
            }

            Signal? signal = null;
            if (state == StrategyState.Idle && previousCandle != null)
            {
                if (previousCandle.High <= previousEma && previousCandle.High <= previousVwap &&
                    candle.Close > emaValue && candle.Close > vwapValue)
                {
                    signal = HandleUpwardsCross(candle, rsiValue ?? 0);
                }
                else if (previousCandle.Low >= previousEma && previousCandle.Low >= previousVwap &&
                         candle.Close < emaValue && candle.Close < vwapValue)
                {
                    signal = HandleDownwardsCross(candle, rsiValue ?? 0);
                }
            }

            previousEma = emaValue.Value;
            previousVwap = vwapValue;
            previousCandle = candle;

            return signal;
        }

        private EntrySignal? HandleUpwardsCross(OhlcvtCandle candle, double rsi)
        {
            if (rsi <= RelativeStrengthIndex.RsiOversold)
            {
                var stopLoss = previousCandle!.Low * (1 - 0.003);
                var takeProfit = RiskRewardCalculator.CalculateTakeProfitFromStopLoss(
                    stopLoss,
                    candle.Close,
                    riskReward.Reward);

                return new EntrySignal()
                {
                    Direction = PositionDirection.Long,
                    Reason = $"Candle crossed above EMA and VWAP, RSI is Oversold",
                    StopLossPrice = stopLoss,
                    TakeProfitPrice = takeProfit,
                };
            }

            return null;
        }

        private EntrySignal? HandleDownwardsCross(OhlcvtCandle candle, double rsi)
        {
            if (rsi >= RelativeStrengthIndex.RsiOverbought)
            {
                var stopLoss = previousCandle!.High * (1 + 0.003);
                var takeProfit = RiskRewardCalculator.CalculateTakeProfitFromStopLoss(
                    stopLoss,
                    candle.Close,
                    riskReward.Reward);

                return new EntrySignal()
                {
                    Direction = PositionDirection.Short,
                    Reason = $"Candle crossed below EMA and VWAP, RSI is Overbought",
                    StopLossPrice = stopLoss,
                    TakeProfitPrice = takeProfit,
                };
            }

            return null;
        }
    }
}
