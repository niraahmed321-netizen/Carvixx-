using System;
using System.Collections;
using System.Collections.Generic;

namespace Carvixx.DataStructures
{
    public class CustomStack<T> : IEnumerable<T>
    {
        private Node<T>? top;

        public CustomStack()
        {
            top = null;
            Count = 0;
        }

        public int Count { get; private set; }

        public void Push(T data)
        {
            Node<T> newNode = new Node<T>(data);

            if (top != null)
                newNode.Next = top;

            top = newNode;
            Count++;
        }

        public T Pop()
        {
            if (top == null)
                throw new InvalidOperationException("Stack is empty.");

            T data = top.Data;
            top = top.Next;
            Count--;

            return data;
        }

        public bool TryPop(out T item)
        {
            if (top == null)
            {
                item = default!;
                return false;
            }

            item = Pop();
            return true;
        }

        public T Peek()
        {
            if (top == null)
                throw new InvalidOperationException("Stack is empty.");

            return top.Data;
        }

        public bool IsEmpty()
        {
            return top == null;
        }

        public void Clear()
        {
            top = null;
            Count = 0;
        }

        public List<T> ToList()
        {
            List<T> list = new List<T>(Count);

            foreach (T value in this)
                list.Add(value);

            return list;
        }

        public IEnumerator<T> GetEnumerator()
        {
            Node<T>? current = top;

            while (current != null)
            {
                yield return current.Data;
                current = current.Next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
