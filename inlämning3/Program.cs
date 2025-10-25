using System;

namespace inlämning3
{
    class Program
    {
        static void Main(string[]args)
        {
            int a = 0;

            for (int i = 1; i <= 5; i++)
            {
                Console.Write($"Skriv in heltal {i}: ");
                int b = int.Parse(Console.ReadLine());
                a += b;
            }

            Console.WriteLine($"Summan av de fem talen är: {a}");
        }
    }
}