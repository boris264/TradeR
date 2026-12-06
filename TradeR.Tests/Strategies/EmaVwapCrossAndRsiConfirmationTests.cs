using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using TradeR.Services.Models.Candles;
using TradeR.Services.Models.Signals;
using TradeR.Services.Strategies;
using TradeR.Services.Strategies.Enums;
using TradeR.SharedKernel.Enums;

namespace TradeR.Tests.Strategies
{
    [TestFixture]
    public class EmaVwapCrossAndRsiConfirmationTests
    {
        private const double PriceTolerance = 1e-9;

        // Short setups are the long ones reflected around this price (3800 - price), which turns each long condition
        // into its short one.
        private const double MirrorPrice = 3800;

        private static readonly DateTime SetupStart = new DateTime(2025, 3, 10, 4, 0, 0, DateTimeKind.Utc);

        private static readonly OhlcvtCandle[] Candles =
        {
            new OhlcvtCandle(1735740000, 1886.00, 1890.04, 1883.44, 1889.35, 128.12, 412),
            new OhlcvtCandle(1735743600, 1889.35, 1900.61, 1882.16, 1895.03, 80.43, 268),
            new OhlcvtCandle(1735747200, 1895.03, 1895.75, 1891.02, 1893.16, 226.87, 701),
            new OhlcvtCandle(1735750800, 1893.16, 1895.15, 1876.43, 1881.80, 240.73, 755),
            new OhlcvtCandle(1735754400, 1881.80, 1886.72, 1868.52, 1875.09, 52.27, 183),
            new OhlcvtCandle(1735758000, 1875.09, 1888.17, 1872.04, 1882.43, 104.42, 349),
            new OhlcvtCandle(1735761600, 1882.43, 1896.42, 1881.23, 1893.40, 83.85, 290),
            new OhlcvtCandle(1735765200, 1893.40, 1906.77, 1886.85, 1901.74, 305.41, 934),
            new OhlcvtCandle(1735768800, 1901.74, 1910.41, 1898.40, 1902.61, 243.21, 768),
            new OhlcvtCandle(1735772400, 1902.61, 1915.66, 1895.65, 1910.52, 252.07, 802),
            new OhlcvtCandle(1735776000, 1910.52, 1916.27, 1908.31, 1915.43, 151.29, 497),
            new OhlcvtCandle(1735779600, 1915.43, 1917.68, 1904.09, 1905.35, 147.29, 481),
            new OhlcvtCandle(1735783200, 1905.35, 1911.85, 1902.07, 1908.61, 123.33, 406),
            new OhlcvtCandle(1735786800, 1908.61, 1916.13, 1897.66, 1903.02, 263.20, 829),
            new OhlcvtCandle(1735790400, 1903.02, 1908.99, 1893.40, 1895.13, 182.81, 587),
            new OhlcvtCandle(1735794000, 1895.13, 1912.18, 1890.45, 1906.88, 289.61, 893),
            new OhlcvtCandle(1735797600, 1906.88, 1921.43, 1904.66, 1915.11, 61.24,  211),
            new OhlcvtCandle(1735801200, 1915.11, 1917.62, 1908.60, 1910.68, 380.02, 1147),
            new OhlcvtCandle(1735804800, 1910.68, 1922.57, 1905.26, 1919.71, 188.47, 603),
            new OhlcvtCandle(1735808400, 1919.71, 1933.60, 1917.22, 1929.66, 136.32, 446),
        };

        [Test]
        public void Next_Setup_ReturnsEntryInTheSetupsDirection([Values] PositionDirection direction)
        {
            var signals = FeedAll(new EmaVwapCrossAndRsiConfirmation(), CreateSetup(direction));

            Assert.That(signals.Take(signals.Count - 1), Is.All.Null);
            Assert.That(signals[^1], Is.InstanceOf<EntrySignal>());
            Assert.That(((EntrySignal)signals[^1]!).Direction, Is.EqualTo(direction));
        }

        [TestCase(PositionDirection.Long, 1810.0535, TestName = "Next_LongSetup_StopLossIsPreviousLowMinusOffset")]
        [TestCase(PositionDirection.Short, 1990.4535, TestName = "Next_ShortSetup_StopLossIsPreviousHighPlusOffset")]
        public void Next_Setup_StopLossIsPreviousCandleExtremeWithOffset(PositionDirection direction, double expectedStopLoss)
        {
            var entry = LastEntry(CreateSetup(direction));

            Assert.That(entry.StopLossPrice, Is.EqualTo(expectedStopLoss).Within(PriceTolerance));
        }

        [TestCase(PositionDirection.Long, 1851.893, TestName = "Next_LongSetup_TakeProfitIsTwiceTheStopDistanceAboveTheClose")]
        [TestCase(PositionDirection.Short, 1947.093, TestName = "Next_ShortSetup_TakeProfitIsTwiceTheStopDistanceBelowTheClose")]
        public void Next_Setup_TakeProfitIsTwiceTheStopDistanceFromTheClose(PositionDirection direction, double expectedTakeProfit)
        {
            var entry = LastEntry(CreateSetup(direction));

            Assert.That(entry.TakeProfitPrice, Is.Not.Null);
            Assert.That(entry.TakeProfitPrice!.Value, Is.EqualTo(expectedTakeProfit).Within(PriceTolerance));
        }

        [Test]
        public void Next_CloseNotPastEma_ReturnsNull([Values] PositionDirection direction)
        {
            var signals = FeedAll(new EmaVwapCrossAndRsiConfirmation(), CreateSetup(direction, signalCloseOffset: 2.6));

            Assert.That(signals, Is.All.Null);
        }

        [Test]
        public void Next_CloseNotPastVwap_ReturnsNull([Values] PositionDirection direction)
        {
            var signals = FeedAll(new EmaVwapCrossAndRsiConfirmation(), CreateSetup(direction, firstSessionCandleVolume: 2000));

            Assert.That(signals, Is.All.Null);
        }

        [Test]
        public void Next_PreviousCandleCrossesEma_ReturnsNull([Values] PositionDirection direction)
        {
            var signals = FeedAll(
                new EmaVwapCrossAndRsiConfirmation(),
                CreateSetup(direction, firstSessionCandleVolume: 400, previousCandleExtremeOffset: 4.0));

            Assert.That(signals, Is.All.Null);
        }

        [Test]
        public void Next_PreviousCandleCrossesVwap_ReturnsNull([Values] PositionDirection direction)
        {
            var signals = FeedAll(new EmaVwapCrossAndRsiConfirmation(), CreateSetup(direction, previousCandleExtremeOffset: 1.6));

            Assert.That(signals, Is.All.Null);
        }

        [Test]
        public void Next_RsiNotExtreme_ReturnsNull([Values] PositionDirection direction)
        {
            var signals = FeedAll(new EmaVwapCrossAndRsiConfirmation(), CreateSetup(direction, signalCloseOffset: 30));

            Assert.That(signals, Is.All.Null);
        }

        [Test]
        public void Next_SetupWhilePositionOpen_ReturnsNull(
            [Values] PositionDirection direction,
            [Values(StrategyState.LongPositionOpened, StrategyState.ShortPositionOpened)] StrategyState openState)
        {
            var strategy = new EmaVwapCrossAndRsiConfirmation();
            var candles = CreateSetup(direction);

            FeedAll(strategy, candles.Take(candles.Length - 1));
            strategy.ChangeState(openState);
            var signal = strategy.Next(candles[^1]);

            Assert.That(signal, Is.Null);
        }

        [Test]
        public void Next_SetupAfterPositionClosed_ReturnsEntry([Values] PositionDirection direction)
        {
            var strategy = new EmaVwapCrossAndRsiConfirmation();
            var candles = CreateSetup(direction);

            strategy.ChangeState(direction == PositionDirection.Long
                ? StrategyState.LongPositionOpened
                : StrategyState.ShortPositionOpened);
            FeedAll(strategy, candles.Take(candles.Length - 1));
            strategy.ChangeState(StrategyState.Idle);
            var signal = strategy.Next(candles[^1]);

            Assert.That(signal, Is.InstanceOf<EntrySignal>());
            Assert.That(((EntrySignal)signal!).Direction, Is.EqualTo(direction));
        }

        [Test]
        public void Next_FirstFourteenCandles_ReturnNull()
        {
            var signals = FeedAll(new EmaVwapCrossAndRsiConfirmation(), Candles.Take(14));

            Assert.That(signals, Has.Count.EqualTo(14));
            Assert.That(signals, Is.All.Null);
        }

        [Test]
        public void Next_CandlesWithoutSetup_ReturnsNoSignal()
        {
            var signals = FeedAll(new EmaVwapCrossAndRsiConfirmation(), Candles);

            Assert.That(signals, Is.All.Null);
        }

        /// <summary>Feeds the candles to the strategy in order and returns the signal it gave for each.</summary>
        private static List<Signal?> FeedAll(EmaVwapCrossAndRsiConfirmation strategy, IEnumerable<OhlcvtCandle> candles)
        {
            return candles.Select(strategy.Next).ToList();
        }

        /// <summary>
        /// Runs a new strategy over the candles and returns the last candle's entry signal, failing the test if there
        /// isn't one.
        /// </summary>
        private static EntrySignal LastEntry(OhlcvtCandle[] candles)
        {
            var signals = FeedAll(new EmaVwapCrossAndRsiConfirmation(), candles);

            Assert.That(signals[^1], Is.InstanceOf<EntrySignal>());

            return (EntrySignal)signals[^1]!;
        }

        /// <summary>
        /// Builds hourly candles that end in a setup in the given direction: 23 falling candles (the last 3 in a new
        /// VWAP session after midnight UTC), 10 flat ones, then the signal candle. For a short, the offsets apply
        /// before mirroring.
        /// </summary>
        /// <param name="direction">The direction of the setup.</param>
        /// <param name="signalCloseOffset">How far the signal candle closes from the flat price.</param>
        /// <param name="firstSessionCandleVolume">The volume of the session's first candle, which moves the VWAP.</param>
        /// <param name="previousCandleExtremeOffset">How far the last flat candle's high reaches above the flat price.</param>
        private static OhlcvtCandle[] CreateSetup(
            PositionDirection direction,
            double signalCloseOffset = 8,
            double firstSessionCandleVolume = 50,
            double previousCandleExtremeOffset = 0.5)
        {
            var candles = new List<OhlcvtCandle>();
            var timestamp = new DateTimeOffset(SetupStart).ToUnixTimeSeconds();
            var price = 2000.0;

            for (int i = 0; i < 23; i++)
            {
                var volume = i < 20 ? 100 : i == 20 ? firstSessionCandleVolume : 50;
                var open = price;
                var close = open - 8;

                candles.Add(new OhlcvtCandle(timestamp, open, open + 1, close - 1, close, volume, 0));

                price = close;
                timestamp += 3600;
            }

            for (int i = 0; i < 10; i++)
            {
                var high = i == 9 ? price + previousCandleExtremeOffset : price + 0.5;

                candles.Add(new OhlcvtCandle(timestamp, price, high, price - 0.5, price, 100, 0));

                timestamp += 3600;
            }

            var signalClose = price + signalCloseOffset;
            candles.Add(new OhlcvtCandle(timestamp, price, signalClose + 1, price - 1.5, signalClose, 100, 0));

            return direction == PositionDirection.Long
                ? candles.ToArray()
                : candles.Select(Mirror).ToArray();
        }

        /// <summary>Reflects the candle's prices around <see cref="MirrorPrice"/>, so its high and low swap.</summary>
        private static OhlcvtCandle Mirror(OhlcvtCandle candle)
        {
            return new OhlcvtCandle(
                candle.Timestamp,
                MirrorPrice - candle.Open,
                MirrorPrice - candle.Low,
                MirrorPrice - candle.High,
                MirrorPrice - candle.Close,
                candle.Volume,
                candle.Trades);
        }
    }
}
