using System;
using System.Collections;
using System.Collections.Generic;

namespace A7
{
    public class MyStack<T> : IEnumerable<T>
    {
        public List<T> Values { get; set; } = new List<T>();
        public int Size => Values.Count;

        public void Push(T item)
        {
            Values.Add(item);
        }

        public T Pop()
        {
            if (Values.Count == 0)
            {
                throw new InvalidOperationException("Stack is empty.");
            }
            int last = Values.Count - 1;
            T value = Values[last];
            Values.RemoveAt(last);
            return value;
        }

        public string Print()
        {
            var ordered = new List<string>(Values.Count);
            for (int i = Values.Count - 1; i >= 0; i--)
            {
                ordered.Add(Values[i]?.ToString() ?? string.Empty);
            }
            return string.Join(" ", ordered);
        }

        public MyQueue<T> Convert()
        {
            var queue = new MyQueue<T>();
            for (int i = Values.Count - 1; i >= 0; i--)
            {
                queue.Enqueue(Values[i]);
            }
            return queue;
        }

        public static MyStack<T> operator +(MyStack<T> s, MyQueue<T> q)
        {
            var result = new MyStack<T>();
            foreach (var item in s.Values)
            {
                result.Push(item);
            }
            foreach (var item in q)
            {
                result.Push(item);
            }
            return result;
        }

        public static MyStack<T> operator +(MyStack<T> s1, MyStack<T> s2)
        {
            var result = new MyStack<T>();
            foreach (var item in s1.Values)
            {
                result.Push(item);
            }
            foreach (var item in s2)
            {
                result.Push(item);
            }
            return result;
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = Values.Count - 1; i >= 0; i--)
            {
                yield return Values[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public class MyQueue<T> : IEnumerable<T>
    {
        public List<T> Values { get; set; } = new List<T>();
        public int Size => Values.Count;

        public void Enqueue(T item)
        {
            Values.Add(item);
        }

        public T Dequeue()
        {
            if (Values.Count == 0)
            {
                throw new InvalidOperationException("Queue is empty.");
            }
            T value = Values[0];
            Values.RemoveAt(0);
            return value;
        }

        public string Print()
        {
            return string.Join(" ", Values);
        }

        public MyStack<T> Convert()
        {
            var stack = new MyStack<T>();
            foreach (var item in Values)
            {
                stack.Push(item);
            }
            return stack;
        }

        public static MyQueue<T> operator +(MyQueue<T> q, MyStack<T> s)
        {
            var result = new MyQueue<T>();
            foreach (var item in q.Values)
            {
                result.Enqueue(item);
            }
            foreach (var item in s)
            {
                result.Enqueue(item);
            }
            return result;
        }

        public static MyQueue<T> operator +(MyQueue<T> q1, MyQueue<T> q2)
        {
            var result = new MyQueue<T>();
            foreach (var item in q1.Values)
            {
                result.Enqueue(item);
            }
            foreach (var item in q2.Values)
            {
                result.Enqueue(item);
            }
            return result;
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < Values.Count; i++)
            {
                yield return Values[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
