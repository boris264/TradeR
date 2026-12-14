using NUnit.Framework;
using TradeR.SharedKernel.Indicators.Momentum;

namespace TradeR.Tests.SharedKernel.Indicators.Momentum
{
    [TestFixture]
    public class RateOfChangeTests
    {
        [Test]
        public void Add_UntilWindowIsNotFull_ReturnsNull()
        {
            var roc = new RateOfChange();

            for (int i = 0; i < 14; i++)
            {
                Assert.IsNull(roc.Add(1));
            }

            Assert.IsNotNull(roc.Add(1));
        }

        [Test]
        public void Add_WhenPeriodIsFull_ReturnsCorrectRateOfChange()
        {
            var roc = new RateOfChange();

            for (int i = 0; i < 14; i++)
            {
                roc.Add(1);
            }

            var changePercent = roc.Add(100);

            Assert.That(changePercent, Is.EqualTo(9900));
        }

        [Test]
        public void Add_WhenPeriodIsFullAndFirstValueIsZero_ReturnsNull()
        {
            var roc = new RateOfChange();

            for (int i = 0; i < 14; i++)
            {
                roc.Add(i);
            }

            var changePercent = roc.Add(100);
            Assert.That(changePercent, Is.Null);
        }

        [Test]
        public void Add_WhenPeriodIsFullAndFirstAndLastValuesAreZero_ReturnsZero()
        {
            var roc = new RateOfChange();

            for (int i = 0; i < 14; i++)
            {
                roc.Add(0);
            }

            var changePercent = roc.Add(0);
            Assert.That(changePercent, Is.Not.NaN);
            Assert.That(changePercent, Is.Zero);
        }
    }
}
