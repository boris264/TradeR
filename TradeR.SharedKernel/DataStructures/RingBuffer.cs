using System;
using System.Collections;
using System.Collections.Generic;

namespace TradeR.SharedKernel.DataStructures
{
    public sealed class RingBuffer<T> : IEnumerable<T>
    {
        private readonly T[] values;

        public T this[int index]
        {
            get
            {
                return values[index];
            }
        }

        public bool Iterated { get; private set; }

        public int NextIndex { get; private set; }

        public int Count { get; private set; }

        public int Capacity { get; init; }

        public RingBuffer(int capacity)
        {
            Capacity = capacity;

            values = new T[capacity];
        }

        public void Add(T value)
        {
            if (Count < Capacity)
            {
                Count++;
            }

            values[NextIndex++] = value;

            Reset();
        }

        public bool Add(T value, out T? discarded)
        {
            if (Count < Capacity)
            {
                Count++;
            }

            discarded = default;

            if (Iterated)
            {
                discarded = values[NextIndex];
            }

            values[NextIndex++] = value;

            Reset();

            return Iterated;
        }

        public void Clear()
        {
            Array.Clear(values);
            NextIndex = 0;
            Count = 0;
            Iterated = false;
        }

        private void Reset()
        {
            if (NextIndex == Capacity)
            {
                NextIndex = 0;
                Iterated = true;
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            return new RingBufferEnumerator(this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private class RingBufferEnumerator : IEnumerator<T>
        {
            private readonly RingBuffer<T> buffer;
            private int readIndex;
            private bool iterated = false;

            public T Current => readIndex == -1 ? default : buffer[readIndex];

            object? IEnumerator.Current => Current;

            public RingBufferEnumerator(RingBuffer<T> buffer)
            {
                this.readIndex = buffer.Iterated ? buffer.NextIndex - 1 : -1;
                this.buffer = buffer;
            }

            public bool MoveNext()
            {
                readIndex++;

                if (readIndex == buffer.Capacity)
                {
                    iterated = true;
                    readIndex = 0;
                }

                return iterated
                    ? readIndex != buffer.NextIndex
                    : (readIndex < buffer.Count && readIndex < buffer.Capacity);
            }

            public void Reset()
            {
                readIndex = buffer.NextIndex - 1;
                iterated = false;
            }

            public void Dispose()
            {
            }
        }
    }
}
