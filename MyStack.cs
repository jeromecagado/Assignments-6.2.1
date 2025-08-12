using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments_6._2._1
{
    class MyStack<T>
    {
        private T[] data;
    }

    class StackArray
    {
        private int top;
        private string[] data;

        public StackArray(int size)
        {
            top = -1;
            data = new string[size];
        }

        public bool IsFull()
        {
            return top == data.Length - 1;
        }

        public bool IsEmpty()
        {
            return top == -1;
        }

        public void Push(string value)
        {
            if (IsFull())
            {
                throw new InvalidOperationException("Stack is full");
            }
            data[++top] = value;
        }

        public string Pop()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("Stach is empty");
            }
            return data[top--];
        }

        public string Peek()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("Stack is empty");
            }
            return data[top];
        }

        public void Display()
        {
            if (IsEmpty())
            {
                Console.WriteLine("Stack is empty.");
                return;
            }
            Console.WriteLine("Stack Elements are:");
            for(int i = top; i >= 0; i--)
            {
                Console.WriteLine(data[i]);
            }
            Console.WriteLine();
        }

    }
}
