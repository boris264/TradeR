using NUnit.Framework;
using TradeR.SharedKernel.Indicators;

namespace TradeR.Tests.SharedKernel.Indicators
{
    [TestFixture]
    public class BollingerBandsTests
    {
        [Test]
        public void Add_UntilTheWindowIsFull_ReturnsNull()
        {
            var bollingerBands = new BollingerBands(period: 20);

            for (int i = 0; i < 19; i++)
            {
                Assert.IsNull(bollingerBands.Add(1));
            }

            Assert.IsNotNull(bollingerBands.Add(1));
        }

        [Test]
        public void Add_OnInitialFullWindowWithoutPreviousErasedValues_ReturnsCorrectAverageAndDeviations()
        {
            var bollingerBands = new BollingerBands(period: 8);
            var values = new double[] { 2, 4, 4, 4, 5, 5, 7, 9 };

            TradeR.SharedKernel.Models.BollingerBands? bands = null;
            foreach (var val in values)
            {
                bands = bollingerBands.Add(val);
            }

            Assert.That(bands, Is.Not.Null);
            using (Assert.EnterMultipleScope())
            {
                Assert.That(bands.Value.Middle, Is.EqualTo(5).Within(IndicatorTestData.Tolerance));
                Assert.That(bands.Value.UpperBand, Is.EqualTo(9).Within(IndicatorTestData.Tolerance));
                Assert.That(bands.Value.LowerBand, Is.EqualTo(1).Within(IndicatorTestData.Tolerance));
            }
        }

        [Test]
        public void Add_WhenOlderValuesGetErasedFromWindow_ReturnsCorrectAverageAndDeviations()
        {
            var bollingerBands = new BollingerBands(period: 8);
            var values = new double[] { 2, 4, 4, 4, 5, 5, 7, 9 };

            TradeR.SharedKernel.Models.BollingerBands? bands = null;
            foreach (var val in values)
            {
                bands = bollingerBands.Add(val);
            }

            bands = bollingerBands.Add(20);

            Assert.That(bands, Is.Not.Null);
            using (Assert.EnterMultipleScope())
            {
                Assert.That(bands.Value.Middle, Is.EqualTo(7.25).Within(IndicatorTestData.Tolerance));
                Assert.That(bands.Value.UpperBand, Is.EqualTo(17.43577439373168).Within(IndicatorTestData.Tolerance));
                Assert.That(bands.Value.LowerBand, Is.EqualTo(-2.9357743937316805).Within(IndicatorTestData.Tolerance));
            }
        }
    }
}
