using System;

namespace StackAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyStack myStack = new MyStack(5);

            myStack.Push(10);
            myStack.Push(20);
            myStack.Push(30);

            Console.WriteLine();

            myStack.Display();

            Console.WriteLine();

            myStack.Peek();

            Console.WriteLine();

            myStack.Pop();

            Console.WriteLine();

            myStack.Display();

            Console.WriteLine();

            myStack.Peek();
        }
    }
}