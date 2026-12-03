using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using Carvixx.Enums;

namespace Carvixx.DataStructures
{
    public class PriorityQueue<T>
    {
        private class PriorityNode
        {
            public T Data { get; set; }
            public ServicePriority Priority { get; set; }
            public PriorityNode Next { get; set; }

            public PriorityNode(T data, ServicePriority priority)
            {
                Data = data;
                Priority = priority;
                Next = null;
            }
        }

        private PriorityNode front;

        public PriorityQueue()
        {
            front = null;
        }

        public void Enqueue(T data, ServicePriority priority)
        {
            PriorityNode newNode = new PriorityNode(data, priority);

            if (front == null || priority > front.Priority)
            {
                newNode.Next = front;
                front = newNode;
                return;
            }

            PriorityNode current = front;

            while (current.Next != null &&
                   current.Next.Priority >= priority)
            {
                current = current.Next;
            }

            newNode.Next = current.Next;
            current.Next = newNode;
        }

        public T Dequeue()
        {
            if (front == null)
                throw new InvalidOperationException("Priority Queue is empty.");

            T data = front.Data;
            front = front.Next;

            return data;
        }

        public T Peek()
        {
            if (front == null)
                throw new InvalidOperationException("Priority Queue is empty.");

            return front.Data;
        }

        public bool IsEmpty()
        {
            return front == null;
        }
    }
}