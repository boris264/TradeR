using System;
using System.Collections;
using System.Collections.Generic;

namespace TradeR.SharedKernel.DataStructures
{
    public sealed class RingBuffer<T> : IEnumerable<T>
    {
        private readonly T[] values;

        public T this[int index] => values[index];

        public bool IsFull => Count == Capacity;

        public int Head { get; private set; }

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

            values[Head++] = value;

            Reset();
        }

        public bool Add(T value, out T? discarded)
        {
            if (Count < Capacity)
            {
                Count++;
            }

            discarded = default;

            if (IsFull)
            {
                discarded = values[Head];
            }

            values[Head++] = value;

            Reset();

            return IsFull;
        }

        public void Clear()
        {
            Array.Clear(values);
            Head = 0;
            Count = 0;
        }

        private void Reset()
        {
            if (Head == Capacity)
            {
                Head = 0;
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
                this.readIndex = buffer.IsFull ? buffer.Head - 1 : -1;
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
                    ? readIndex != buffer.Head
                    : (readIndex < buffer.Count && readIndex < buffer.Capacity);
            }

            public void Reset()
            {
                readIndex = buffer.Head - 1;
                iterated = false;
            }

            public void Dispose()
            {
            }
        }
    }
}
