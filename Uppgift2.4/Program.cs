using System;

namespace Uppgift2_4
{
    class Program
    {
        static void Main(string[] args)

        {
            Console.Write("Lön för anställd 1: ");
            int lon1 = int.Parse(Console.ReadLine());

            Console.Write("Lön för anställd 2: ");
            int lon2 = int.Parse(Console.ReadLine());

            Console.Write("Lön för anställd 3: ");
            int lon3 = int.Parse(Console.ReadLine());

            int medel = (lon1 + lon2 + lon3) / 3;

            Console.WriteLine($"Medellönen är {medel} kronor.");
        }
    }
}
