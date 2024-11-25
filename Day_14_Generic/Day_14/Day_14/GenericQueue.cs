using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_14
{

    //Queue (Task 3)
    public class GenericQueue<T>
    {
        private T[] items;
        private int head; 
        private int tail;
        private int count; 
        private int _capacity; 

        public GenericQueue(int capacity = 10)
        {
            _capacity = capacity;
            items = new T[_capacity];
            head = 0;
            tail = 0;
            count = 0;
        }

        public void Enqueue(T item)
        {
            if (count == _capacity)
            {
                Resize();
            }

            items[tail] = item;
            tail = (tail + 1) % _capacity;
            count++;
        }

        public T Dequeue()
        {
            if (count == 0)
            {
                Console.WriteLine("The queue is empty.");
            }

            T item = items[head];
            items[head] = default(T); 
            head = (head + 1) % _capacity;
            count--;
            return item;
        }

        public T Peek()
        {
            if (count == 0)
            {
                Console.WriteLine("The queue is empty.");
            }

            return items[head];
        }

        public int Count => count;

        private void Resize()
        {
            int newCapacity = _capacity * 2;
            T[] newArray = new T[newCapacity];

            for (int i = 0; i < count; i++)
            {
                newArray[i] = items[(head + i) % _capacity];
            }

            items = newArray;
            head = 0;
            tail = count;
            _capacity = newCapacity;
        }
    }
}
