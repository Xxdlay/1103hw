using System;

namespace Homework
{
    internal class PriorityQueue<T>
    {
        private struct PriorityItem
        {
            public T Value;
            public int Priority;
        }

        private PriorityItem[] _items;
        private int _count;

        public int Count
        {
            get { return _count; }
        }

        public PriorityQueue(int capacity = 8)
        {
            _items = new PriorityItem[capacity];
            _count = 0;
        }

        public bool IsEmpty()
        {
            return _count == 0;
        }

        public void Clear()
        {
            for (int i = 0; i < _count; i++)
            {
                _items[i] = default(PriorityItem);
            }
            _count = 0;
        }

        public void Enqueue(T item, int priority)
        {
            if (_count == _items.Length)
            {
                Resize();
            }

            PriorityItem newItem = new PriorityItem();
            newItem.Value = item;
            newItem.Priority = priority;

            _items[_count] = newItem;
            _count++;
        }

        public T Dequeue()
        {
            if (_count == 0)
            {
                throw new InvalidOperationException("Queue is empty");
            }

            int bestIndex = GetHighestPriorityIndex();
            T result = _items[bestIndex].Value;

            for (int i = bestIndex; i < _count - 1; i++)
            {
                _items[i] = _items[i + 1];
            }

            _count--;
            _items[_count] = default(PriorityItem);
            return result;
        }

        public T Peek()
        {
            if (_count == 0)
            {
                throw new InvalidOperationException("Queue is empty");
            }

            int bestIndex = GetHighestPriorityIndex();
            return _items[bestIndex].Value;
        }

        private int GetHighestPriorityIndex()
        {
            int bestIndex = 0;
            for (int i = 1; i < _count; i++)
            {
                if (_items[i].Priority > _items[bestIndex].Priority)
                {
                    bestIndex = i;
                }
            }
            return bestIndex;
        }

        private void Resize()
        {
            PriorityItem[] newArr = new PriorityItem[_items.Length * 2];
            for (int i = 0; i < _count; i++)
            {
                newArr[i] = _items[i];
            }
            _items = newArr;
        }
    }
}