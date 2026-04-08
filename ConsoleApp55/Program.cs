using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        int number = int.Parse(Console.ReadLine());

        int result = Sum(number);

        Console.WriteLine(result);
        ShowSteps(number);
        Console.WriteLine(" = " + result);
    }

    static int Sum(int n)
    {
        if (n == 1)
        {
            return 1;
        }

        return n + Sum(n - 1);
    }

    static void ShowSteps(int n)
    {
        if (n == 1)
        {
            Console.Write("1");
            return;
        }

        Console.Write(n + " + ");
        ShowSteps(n - 1);
    }
}