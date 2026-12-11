using NUnit.Framework;
using TradeR.SharedKernel.DataStructures;

namespace TradeR.Tests.DataStructures
{
    [TestFixture]
    public class RingBufferTests
    {
        [Test]
        public void Add_AddingMoreItemsThanCapacity_StartsFromBeginning()
        {
            var buffer = new RingBuffer<int>(3);
            buffer.Add(1);
            buffer.Add(2);
            buffer.Add(3);

            Assert.That(buffer[0], Is.EqualTo(1));

            buffer.Add(4);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(buffer[0], Is.EqualTo(4));
                Assert.That(buffer[1], Is.EqualTo(2));
            }
        }

        [Test]
        public void Add_AddingMoreItemsThanCapacity_StartsFromBeginningAndReturnsDiscardedValue()
        {
            var buffer = new RingBuffer<int>(3);
            buffer.Add(1);
            buffer.Add(2);
            buffer.Add(3);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(buffer[0], Is.EqualTo(1));
                Assert.That(buffer.Add(4, out int discarded));

                Assert.That(buffer[0], Is.EqualTo(4));
                Assert.That(discarded, Is.EqualTo(1));
            }
        }

        [Test]
        public void Add_AddingLessItemsThanCapacityAndIterating_ReturnsOnlyTheAddedValues()
        {
            var buffer = new RingBuffer<int>(5);
            buffer.Add(1);
            buffer.Add(2);
            buffer.Add(3);

            int i = 1;
            foreach (var item in buffer)
            {
                Assert.That(item, Is.EqualTo(i++));
            }

            Assert.That(i, Is.EqualTo(4));
        }

        [Test]
        public void Add_ReplacingEveryItemTwice_ReturnsCorrectValues()
        {
            var buffer = new RingBuffer<int>(3);

            for (int i = 0; i < 9; i++)
            {
                buffer.Add(i);
            }

            int j = 6;
            foreach (var item in buffer)
            {
                Assert.That(item, Is.EqualTo(j++));
            }

            Assert.That(j, Is.EqualTo(9));
        }

        [Test]
        public void Clear_CallingTheMethod_ClearsTheBuffer()
        {
            var buffer = new RingBuffer<int>(3);
            buffer.Add(1);
            buffer.Add(2);
            buffer.Add(3);

            Assert.That(buffer[0], Is.EqualTo(1));

            buffer.Clear();
            Assert.That(buffer[0], Is.Default);

            buffer.Add(1);
            Assert.That(buffer[0], Is.EqualTo(1));
        }

        [Test]
        public void Clear_ClearingTheBufferThenAddingOneItemAndIterating_ReturnsOnlyTheOneItem()
        {
            var buffer = new RingBuffer<int>(3);
            buffer.Add(1);
            buffer.Add(2);
            buffer.Add(3);

            Assert.That(buffer[0], Is.EqualTo(1));

            buffer.Clear();
            Assert.That(buffer[0], Is.Default);

            buffer.Add(3);

            AssertItemsAreInCorrectOrder(buffer, [3]);
        }

        [Test]
        public void IEnumerable_IteratingOverTheListAfterInitialFill_ReturnsItemsInCorrectOrder()
        {
            var buffer = new RingBuffer<int>(3);

            buffer.Add(1);
            buffer.Add(2);
            buffer.Add(3);

            int i = 1;
            foreach (var item in buffer)
            {
                Assert.That(item, Is.EqualTo(i++));
            }

            Assert.That(i, Is.EqualTo(4));
        }

        [Test]
        public void IEnumerable_IteratingOverTheListAfterTheFirstDiscard_ReturnsItemsInCorrectOrder()
        {
            var buffer = new RingBuffer<int>(3);

            buffer.Add(1);
            buffer.Add(2);
            buffer.Add(3);
            buffer.Add(4);

            int[] targetItems = [2, 3, 4];
            AssertItemsAreInCorrectOrder(buffer, targetItems);
        }

        [Test]
        public void IEnumerable_BreakingTheLoop_RestartsForeachFromBeginning()
        {
            var buffer = new RingBuffer<int>(3);

            buffer.Add(1);
            buffer.Add(2);
            buffer.Add(3);
            buffer.Add(4);

            foreach (var item in buffer)
            {
                if (item == 3)
                {
                    break;
                }
            }

            int[] targetItems = [2, 3, 4];
            AssertItemsAreInCorrectOrder(buffer, targetItems);
        }

        [Test]
        public void IEnumerable_BeforeLooping_CurrentIsDefaultValue()
        {
            var buffer = new RingBuffer<int>(3);

            Assert.That(buffer.GetEnumerator().Current, Is.Default);
        }

        [Test]
        public void IEnumerable_IteratingOverTheListTwice_ReturnsItemsInCorrectOrder()
        {
            var buffer = new RingBuffer<int>(3);

            buffer.Add(1);
            buffer.Add(2);
            buffer.Add(3);

            int i = 1;
            foreach (var item in buffer)
            {
                Assert.That(item, Is.EqualTo(i++));
            }

            Assert.That(i, Is.EqualTo(4));

            i = 1;
            foreach (var item in buffer)
            {
                Assert.That(item, Is.EqualTo(i++));
            }

            Assert.That(i, Is.EqualTo(4));
        }

        [Test]
        public void IEnumerable_IteratingOverEmptyList_DoesntEnterForeach()
        {
            var buffer = new RingBuffer<int>(3);

            int i = 1;
            foreach (var _ in buffer)
            {
                i++;
            }

            Assert.That(i, Is.EqualTo(1));
        }

        private static void AssertItemsAreInCorrectOrder(RingBuffer<int> buffer, int[] targetItems)
        {
            int i = 0;
            foreach (var item in buffer)
            {
                Assert.That(item, Is.EqualTo(targetItems[i++]));
            }

            Assert.That(i, Is.EqualTo(targetItems.Length));
        }
    }
}
