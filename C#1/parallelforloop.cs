using System;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        Console.WriteLine("Parallel loop example:");

        
        Parallel.For(1, 11, i =>
        {
            Console.WriteLine($"Number {i} printed by thread {System.Threading.Thread.CurrentThread.ManagedThreadId}");
        });

        Console.WriteLine("Loop finished!");
    }
}