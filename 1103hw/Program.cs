using System;

namespace Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Task 1
            int a = 10;
            int b = 25;
            Console.WriteLine($"Before Swap: a = {a}, b = {b}");
            Swap(ref a, ref b);
            Console.WriteLine($"After Swap: a = {a}, b = {b}");

            string s1 = "first";
            string s2 = "second";
            Console.WriteLine($"Before Swap: s1 = {s1}, s2 = {s2}");
            Swap(ref s1, ref s2);
            Console.WriteLine($"After Swap: s1 = {s1}, s2 = {s2}");

            Console.WriteLine("==========");

            // Task 2
            PriorityQueue<string> pq = new PriorityQueue<string>();
            pq.Enqueue("Low task", 1);
            pq.Enqueue("High task", 10);
            pq.Enqueue("Medium task", 5);
            pq.Enqueue("Urgent task", 10);

            Console.WriteLine($"PQ Count: {pq.Count}, Peek: {pq.Peek()}");
            while (!pq.IsEmpty())
            {
                Console.WriteLine($"Dequeue: {pq.Dequeue()}");
            }

            Console.WriteLine("==========");

            // Task 3
            CircularQueue<int> cq = new CircularQueue<int>(3);
            cq.Enqueue(100);
            cq.Enqueue(200);
            cq.Enqueue(300);
            Console.WriteLine($"CQ Count: {cq.Count}, IsFull: {cq.IsFull()}, Peek: {cq.Peek()}");
            Console.WriteLine($"Dequeue: {cq.Dequeue()}");
            cq.Enqueue(400);
            Console.WriteLine($"CQ Count: {cq.Count}, Peek: {cq.Peek()}");
            while (!cq.IsEmpty())
            {
                Console.WriteLine($"Dequeue: {cq.Dequeue()}");
            }

            Console.WriteLine("==========");

            // Task 4
            SinglyLinkedList<int> list = new SinglyLinkedList<int>();
            list.AddLast(10);
            list.AddLast(20);
            list.AddFirst(5);
            list.AddLast(30);

            Console.Write("List items: ");
            list.Print();
            Console.WriteLine($"Count: {list.Count}, Contains 20: {list.Contains(20)}, Remove 20: {list.Remove(20)}");
            Console.Write("List after remove: ");
            list.Print();
        }

        static void Swap<T>(ref T first, ref T second)
        {
            T temp = first;
            first = second;
            second = temp;
        }
    }
}