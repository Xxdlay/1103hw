using System;

namespace Homework
{
    internal class SinglyLinkedList<T>
    {
        private class Node
        {
            public T Value;
            public Node Next;

            public Node(T value)
            {
                Value = value;
                Next = null;
            }
        }

        private Node _head;
        private int _count;

        public int Count
        {
            get { return _count; }
        }

        public bool IsEmpty
        {
            get { return _count == 0; }
        }

        public SinglyLinkedList()
        {
            _head = null;
            _count = 0;
        }

        public void AddFirst(T value)
        {
            Node newNode = new Node(value);
            newNode.Next = _head;
            _head = newNode;
            _count++;
        }

        public void AddLast(T value)
        {
            Node newNode = new Node(value);
            if (_head == null)
            {
                _head = newNode;
            }
            else
            {
                Node current = _head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }
            _count++;
        }

        public bool Remove(T value)
        {
            if (_head == null)
            {
                return false;
            }

            if (Equals(_head.Value, value))
            {
                _head = _head.Next;
                _count--;
                return true;
            }

            Node current = _head;
            while (current.Next != null)
            {
                if (Equals(current.Next.Value, value))
                {
                    current.Next = current.Next.Next;
                    _count--;
                    return true;
                }
                current = current.Next;
            }

            return false;
        }

        public bool Contains(T value)
        {
            Node current = _head;
            while (current != null)
            {
                if (Equals(current.Value, value))
                {
                    return true;
                }
                current = current.Next;
            }
            return false;
        }

        public void Clear()
        {
            _head = null;
            _count = 0;
        }

        public void Print()
        {
            Node current = _head;
            while (current != null)
            {
                Console.Write(current.Value + " ");
                current = current.Next;
            }
            Console.WriteLine();
        }
    }
}