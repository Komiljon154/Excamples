using MoneyChangeChain.Services;
using System;

namespace MoneyChangeChain
{
    class Program
    {
        static void Main()
        {
            var changeService = new MoneyChangeService();

            while (true)
            {
                Console.WriteLine("Input ");
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int num))
                {
                    continue;
                }
                int[] result = changeService.ProcessChange(num);

                Console.WriteLine($"100 =>: {result[0]} ");
                Console.WriteLine($"75 =>: {result[1]}");
                Console.WriteLine($"50 =>: {result[2]}");
                Console.WriteLine($"10 =>: {result[3]}");
                Console.WriteLine($"5 =>: {result[4]}");
                Console.WriteLine($"1 =>: {result[5]}");
            }
            Console.WriteLine("Dastur tugadi. Kalit bosing...");
            Console.ReadKey();
        }
    }
}
