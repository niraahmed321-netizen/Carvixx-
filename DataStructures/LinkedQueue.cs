using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace Carvixx.DataStructures
{
    public class LinkedQueue<T>
    {
        private Node<T> front;
        private Node<T> rear;

        public LinkedQueue()
        {
            front = null;
            rear = null;
        }

        public void Enqueue(T data)
        {
            Node<T> newNode = new Node<T>(data);

            if (rear == null)
            {
                front = rear = newNode;
                return;
            }

            rear.Next = newNode;
            rear = newNode;
        }

        public T Dequeue()
        {
            if (front == null)
                throw new InvalidOperationException("Queue is empty.");

            T data = front.Data;
            front = front.Next;

            if (front == null)
                rear = null;

            return data;
        }

        public bool IsEmpty()
        {
            return front == null;
        }
    }
}