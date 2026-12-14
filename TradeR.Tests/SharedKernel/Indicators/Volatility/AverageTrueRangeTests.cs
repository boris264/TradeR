using NUnit.Framework;
using TradeR.SharedKernel.Indicators.Volatility;

namespace TradeR.Tests.SharedKernel.Indicators.Volatility
{
    [TestFixture]
    public class AverageTrueRangeTests
    {
        [Test]
        public void Add_WhenMAIsNotLoaded_ReturnsNull()
        {
            var atr = new AverageTrueRange(period: 4);

            for (int i = 0; i < 3; i++)
            {
                Assert.IsNull(atr.Add(i + 1, i, i - 1));
            }
        }

        [Test]
        public void Add_WithCorrectData_ReturnsCorrectAtr()
        {
            var atr = new AverageTrueRange(period: 4);

            atr.Add(high: 21.95, previousClose: 21.51, low: 20.22);
            atr.Add(high: 22.25, previousClose: 21.61, low: 21.10);
            atr.Add(high: 21.50, previousClose: 20.83, low: 20.34);
            atr.Add(high: 23.25, previousClose: 22.65, low: 22.13);
            atr.Add(high: 23.03, previousClose: 22.41, low: 21.87);

            var range = atr.Add(high: 23.34, previousClose: 22.67, low: 22.18);

            Assert.That(range, Is.EqualTo(1.233125).Within(IndicatorTestData.Tolerance));
        }
    }
}
