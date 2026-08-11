using System;

namespace StackAssignment
{
    public class MyStack
    {
        private int[] stack;
        private int top;

        public MyStack(int size)
        {
            stack = new int[size];
            top = -1;
        }

        // PUSH - adds an item
        public void Push(int value)
        {
            if (top == stack.Length - 1)
            {
                Console.WriteLine("Stack is full.");
                return;
            }

            top++;
            stack[top] = value;

            Console.WriteLine(value + " was pushed into the stack.");
        }

        // POP - removes the top item
        public void Pop()
        {
            if (top == -1)
            {
                Console.WriteLine("Stack is empty.");
                return;
            }

            Console.WriteLine(stack[top] + " was popped from the stack.");

            top--;
        }

        // PEEK - looks at the top item
        public void Peek()
        {
            if (top == -1)
            {
                Console.WriteLine("Stack is empty.");
                return;
            }

            Console.WriteLine("Top element is: " + stack[top]);
        }

        // DISPLAY - shows the stack
        public void Display()
        {
            if (top == -1)
            {
                Console.WriteLine("Stack is empty.");
                return;
            }

            Console.WriteLine("Stack:");

            for (int i = top; i >= 0; i--)
            {
                Console.WriteLine(stack[i]);
            }
        }
    }
}