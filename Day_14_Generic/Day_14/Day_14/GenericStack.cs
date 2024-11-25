using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_14
{

    //Stack (Task 4)
    class GenericStack<T>
    {
        private T[] items; 
        private int count; 
        private int _capacity;

        public GenericStack(int capacity = 10)
        {
            _capacity = capacity;
            items = new T[_capacity];
            count = 0;
        }

        public void Push(T item)
        {
            if (count == _capacity)
            {
                Resize();
            }

            items[count] = item;
            count++;
        }

        public T Pop()
        {
            if (count == 0)
            {
                Console.WriteLine("The stack is empty.");
            }

            T item = items[count - 1];
            items[count - 1] = default(T); 
            count--;
            return item;
        }

        public T Peek()
        {
            if (count == 0)
            {
                Console.WriteLine("The stack is empty.");
            }

            return items[count - 1];
        }

        public int Count => count;

        private void Resize()
        {
            int newCapacity = _capacity * 2;
            T[] newArray = new T[newCapacity];

            for (int i = 0; i < count; i++)
            {
                newArray[i] = items[i];
            }

            items = newArray;
            _capacity = newCapacity;
        }
    }

}
