using System;
using TradeR.Services.Models.Candles;
using TradeR.Services.Models.Signals;
using TradeR.Services.Strategies.Enums;
using TradeR.SharedKernel.Common;
using TradeR.SharedKernel.Enums;
using TradeR.SharedKernel.Indicators.Trend;

namespace TradeR.Services.Strategies
{
    public sealed class OpeningRangeBreakout : Strategy
    {
        private readonly SimpleMovingAverage sma;
        private readonly TimeOnly openingRangeUtc = TimeOnly.MinValue;

        private bool tradedToday = false;
        private OhlcvtCandle? openingRangeCandle;

        public override string Name => "Opening Range Breakout (UTC)";

        public override int CandlesToPreload => 1200;

        public OpeningRangeBreakout()
        {
            sma = SimpleMovingAverage.Create(period: 200).Value;
        }

        public override Signal? Next(OhlcvtCandle candle)
        {
            var smaValue = sma.Add(candle.Close);

            if (smaValue == null)
            {
                return null;
            }

            var candleTime = TimeOnly.FromDateTime(DateTimeOffset
                .FromUnixTimeSeconds(candle.Timestamp)
                .ToUniversalTime()
                .DateTime);

            if (candleTime == openingRangeUtc)
            {
                openingRangeCandle = candle;
                tradedToday = false;

                return null;
            }

            if (openingRangeCandle == null)
            {
                return null;
            }

            if (state == StrategyState.Idle && !tradedToday)
            {
                return HandleEntrySignal(candle, smaValue.Value);
            }

            return null;
        }

        private EntrySignal? HandleEntrySignal(OhlcvtCandle candle, double smaValue)
        {
            if (openingRangeCandle == null)
            {
                return null;
            }

            if (candle.Open < candle.Close &&
                candle.Close > openingRangeCandle.High &&
                candle.Close > smaValue)
            {
                var stopLoss = openingRangeCandle.Low;
                var takeProfit = RiskRewardCalculator.CalculateTakeProfitFromStopLoss(
                    stopLoss,
                    candle.Close);

                tradedToday = true;
                return new EntrySignal()
                {
                    Reason = "Candle closed above the ORB",
                    Direction = PositionDirection.Long,
                    StopLossPrice = stopLoss,
                    TakeProfitPrice = takeProfit,
                };
            }
            else if (candle.Open > candle.Close &&
                     candle.Close < openingRangeCandle.Low &&
                     candle.Close < smaValue)
            {
                var stopLoss = openingRangeCandle.High;
                var takeProfit = RiskRewardCalculator.CalculateTakeProfitFromStopLoss(
                    stopLoss,
                    candle.Close);

                tradedToday = true;
                return new EntrySignal()
                {
                    Reason = "Candle closed below the ORB",
                    Direction = PositionDirection.Short,
                    StopLossPrice = stopLoss,
                    TakeProfitPrice = takeProfit,
                };
            }

            return null;
        }
    }
}
