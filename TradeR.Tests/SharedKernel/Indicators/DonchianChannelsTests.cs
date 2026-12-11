using NUnit.Framework;
using TradeR.SharedKernel.Indicators;

namespace TradeR.Tests.SharedKernel.Indicators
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
                indicator.Add(i * 2, i);
            }

            var channels = indicator.Add(40, 20);

            Assert.That(channels, Is.Not.Null);
            using (Assert.EnterMultipleScope())
            {
                Assert.That(channels.Value.High, Is.EqualTo(40));
                Assert.That(channels.Value.Low, Is.Zero);
                Assert.That(channels.Value.Middle, Is.EqualTo(20));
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
    }
}
