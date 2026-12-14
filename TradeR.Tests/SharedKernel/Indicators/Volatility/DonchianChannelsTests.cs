using NUnit.Framework;
using TradeR.SharedKernel.Indicators.Volatility;
using TradeR.SharedKernel.Models;

namespace TradeR.Tests.SharedKernel.Indicators.Volatility
{
    [TestFixture]
    public class DonchianChannelsTests
    {
        [Test]
        public void Add_UntilWindowIsNotFull_ReturnNull()
        {
            var indicator = new DonchianChannels();

            for (int i = 0; i < 19; i++)
            {
                Assert.IsNull(indicator.Add(i, i));
            }
        }

        [Test]
        public void Add_WhenWindowIsFull_ReturnsStructWithCorrectValues()
        {
            var indicator = new DonchianChannels();

            for (int i = 0; i < 19; i++)
            {
                indicator.Add(i * 2 + 1, i + 1);
            }

            var channels = indicator.Add(40, 21);

            Assert.That(channels, Is.Not.Null);
            using (Assert.EnterMultipleScope())
            {
                Assert.That(channels.Value.High, Is.EqualTo(40));
                Assert.That(channels.Value.Low, Is.EqualTo(1));
                Assert.That(channels.Value.Middle, Is.EqualTo(20.5));
            }
        }

        [Test]
        public void Add_WhenWindowIsFullAndWeOverwriteTheFirstValue_ReturnsStructWithCorrectValues()
        {
            var indicator = new DonchianChannels();

            for (int i = 0; i < 20; i++)
            {
                indicator.Add(i * 2, i);
            }

            var channels = indicator.Add(1000, -1);

            Assert.That(channels, Is.Not.Null);
            using (Assert.EnterMultipleScope())
            {
                Assert.That(channels.Value.High, Is.EqualTo(1000));
                Assert.That(channels.Value.Low, Is.EqualTo(-1));
                Assert.That(channels.Value.Middle, Is.EqualTo(499.5));
            }
        }

        [Test]
        public void Add_WhenWindowIsFullAndChannelsAreDifferentThatPreviousWindow_ReturnsStructWithCorrectValues()
        {
            var indicator = new DonchianChannels();

            for (int i = 0; i < 20; i++)
            {
                indicator.Add(i * 4, i);
            }

            DonchianChannel? channels = null;
            for (int i = 0; i < 20; i++)
            {
                channels = indicator.Add(i * 3 + 1, i * 2 + 1);
            }


            Assert.That(channels, Is.Not.Null);
            using (Assert.EnterMultipleScope())
            {
                Assert.That(channels.Value.High, Is.EqualTo(58));
                Assert.That(channels.Value.Low, Is.EqualTo(1));
                Assert.That(channels.Value.Middle, Is.EqualTo(29.5));
            }
        }
    }
}
