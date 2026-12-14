using NUnit.Framework;
using TradeR.SharedKernel.Indicators.Momentum;
using TradeR.SharedKernel.Models;

namespace TradeR.Tests.SharedKernel.Indicators.Momentum
{
    [TestFixture]
    public class MovingAverageConvergenceDivergenceTests
    {
        [Test]
        public void Add_ReturnsNull_UntilAllMovingAveragesAreWarmedUp()
        {
            var macd = new MovingAverageConvergenceDivergence();

            // Test warming up the MACD line
            for (int i = 0; i < 25; i++)
            {
                Assert.IsNull(macd.Add(1));
            }

            // Test warming up the signal line
            for (int i = 0; i < 8; i++)
            {
                Assert.IsNull(macd.Add(1));
            }

            Assert.IsNotNull(macd.Add(1));
        }

        [Test]
        public void Add_ReturnsCorrectAverages_WhenMovingAveragesAreWarmedUp()
        {
            var macd = new MovingAverageConvergenceDivergence(shortEmaPeriod: 2, longEmaPeriod: 4, signalEmaPeriod: 2);
            var values = new double[] { 1, 2, 3, 4, 5, 6 };

            // shortEmaK = 2 / (2 + 1) = 0.6666666666666667; seed = 1.5
            // longEmaK = 2 / (4 + 1); = 0.4; seed = 2.5
            // signalEmaEmaK = 2 / (2 + 1); 0.6666666666666667;

            Macd? signal = null;
            foreach (var value in values)
            {
                signal = macd.Add(value);
            }

            // Short Line
            // 3: (3 - 1.5) * 0.6666666666666667 + 1.5 = 2.5
            // 4: (4 - 2.5) * 0.6666666666666667 + 2.5 = 3.5
            // 5: (5 - 3.5) * 0.6666666666666667 + 3.5 = 4.5
            // 6: (6 - 4.5) * 0.6666666666666667 + 4.5 = 5.5

            // Long Line
            // 5: (5 - 2.5) * 0.4 + 2.5 = 3.5
            // 6: (6 - 3.5) * 0.4 + 3.5 = 4.5

            // Signal Line
            // 5: (4.5 - 3.5) = 1
            // 6: seed = (1 + (5.5 - 4.5)) / 2 = 1

            Assert.That(signal, Is.Not.Null);
            using (Assert.EnterMultipleScope())
            {
                Assert.That(signal.Value.MacdLine, Is.EqualTo(1));
                Assert.That(signal.Value.SignalLine, Is.EqualTo(1));
                Assert.That(signal.Value.Histogram, Is.EqualTo(0));
            }
        }

        [Test]
        public void Add_ReturnsCorrectAveragesOnUnevenData_WhenMovingAveragesAreWarmedUp()
        {
            var macd = new MovingAverageConvergenceDivergence(shortEmaPeriod: 2, longEmaPeriod: 4, signalEmaPeriod: 2);
            var values = new double[] { 1, 2, 4, 3, 5, 7, 6, 8 };

            // shortEmaK = 2 / (2 + 1) = 0.6666666666666667; seed = 1.5
            // longEmaK = 2 / (4 + 1); = 0.4; seed = 2.5
            // signalEmaEmaK = 2 / (2 + 1); 0.6666666666666667;

            Macd? signal = null;
            foreach (var value in values)
            {
                signal = macd.Add(value);
            }

            // Short Line
            // 4: (4 - 1.5) * 0.6666666666666667 + 1.5 = 3.166666666666667
            // 3: (3 - 3.166666666666667) * 0.6666666666666667 + 3.166666666666667 = 3.055555555555556
            // 5: (5 - 3.055555555555556) * 0.6666666666666667 + 3.055555555555556 = 4.351851851851852
            // 7: (7 - 4.351851851851852) * 0.6666666666666667 + 4.351851851851852 = 6.117283950617284
            // 6: (6 - 6.117283950617284) * 0.6666666666666667 + 6.117283950617284 = 6.039094650205762
            // 8: (8 - 6.039094650205762) * 0.6666666666666667 + 6.039094650205762 = 7.346364883401921

            // Long Line
            // 5: (5 - 2.5) * 0.4 + 2.5 = 3.5
            // 7: (7 - 3.5) * 0.4 + 3.5 = 4.9
            // 6: (6 - 4.9) * 0.4 + 4.9 = 5.34
            // 8: (8 - 5.34) * 0.4 + 5.34 = 6.404

            // Signal Line
            // 3: 3.055555555555556 - 2.5 = 0.5555555555555558
            // 5: (0.5555555555555558 + (4.351851851851852 - 3.5)) / 2 = 0.7037037037037039
            // 7: ((6.117283950617284 - 4.9) - 0.7037037037037039) * 0.6666666666666667 + 0.7037037037037039 = 1.0460905349794238
            // 6: ((6.039094650205762 - 5.34) - 1.0460905349794238) * 0.6666666666666667 + 1.0460905349794238 = 0.8147599451303158
            // 8: ((7.346364883401921 - 6.404) - 0.8147599451303158) * 0.6666666666666667 + 0.8147599451303158 = 0.8998299039780525

            Assert.That(signal, Is.Not.Null);
            using (Assert.EnterMultipleScope())
            {
                Assert.That(signal.Value.SignalLine, Is.EqualTo(0.8998299039780525).Within(IndicatorTestData.Tolerance));
                Assert.That(signal.Value.MacdLine, Is.EqualTo(0.9423648834019209).Within(IndicatorTestData.Tolerance));
                Assert.That(signal.Value.Histogram, Is.EqualTo(0.04253497942386841).Within(IndicatorTestData.Tolerance));
            }
        }
    }
}
