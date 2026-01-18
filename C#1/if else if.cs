using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter three numbers: ");
        int a = Convert.ToInt32(Console.ReadLine());
        int b = Convert.ToInt32(Console.ReadLine());
        int c = Convert.ToInt32(Console.ReadLine());

        if (a > b && a > c)
            Console.WriteLine($"{a} is the largest");
        else if (b > c)
            Console.WriteLine($"{b} is the largest");
        else
            Console.WriteLine($"{c} is the largest");
    }
}
