using System;

namespace BolunebilenSayilar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Lütfen bir sayı giriniz: ");
            int n = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("\n3'e bölünebilen sayılar:");
            for (int i = 1; i <= n; i++)
            {
                if (i % 3 == 0)
                    Console.Write(i + " ");
            }

            Console.WriteLine("\n\n5'e bölünebilen sayılar:");
            for (int i = 1; i <= n; i++)
            {
                if (i % 5 == 0)
                    Console.Write(i + " ");
            }

            Console.WriteLine();
        }
    }
}
