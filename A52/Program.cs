using System;

namespace A52
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hur många heltal vill du skriva in?");
            int[] heltal = new int[Int32.Parse(Console.ReadLine())];
            Console.WriteLine("Skriv in talen:");
            for(int i = 0; i < heltal.Length; i++)
            {
                heltal[i] = Int32.Parse(Console.ReadLine());
            }
            Console.WriteLine("Detta är talen du skrev in:");
            for(int i = 0;i < heltal.Length; i++)
            {
                Console.WriteLine($"Tal nr{i+1}: {heltal[i]}");
            }
        }
    }
}