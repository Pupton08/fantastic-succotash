// Fibonacci (recursive)
using System;
class Program
{
    static void Main()
    {
        // Here is your empty program!
        Console.Clear();
        Console.WriteLine("Fibonacci");
        Console.WriteLine("---------");
        Console.WriteLine("Enter a number:");
        int number = Convert.ToInt32(Console.ReadLine());
        int fib = Fibonacci(number);
        Console.WriteLine($"The {number}th number in the Fibonacci sequence is {fib}");
    }

    static int Fibonacci(int n)
    {
        // Your code here
    }
}
