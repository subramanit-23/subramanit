using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter your grade (A/B/C/D/F): ");
        char grade = Convert.ToChar(Console.ReadLine().ToUpper());

        switch (grade)
        {
            case 'A':
                Console.WriteLine("Excellent!");
                break;
            case 'B':
                Console.WriteLine("Good!");
                break;
            case 'C':
                Console.WriteLine("Average!");
                break;
            case 'D':
                Console.WriteLine("Poor!");
                break;
            case 'F':
                Console.WriteLine("Fail!");
                break;
            default:
                Console.WriteLine("Invalid grade");
                break;
        }
    }
}