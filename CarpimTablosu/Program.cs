using System;

namespace CarpimTablosu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("                     -------------------------------- Çarpım Tablosu --------------------------------");
            Console.Write("Lütfen bir sayı giriniz : ");
            int sayi = Convert.ToInt32(Console.ReadLine());
            int carpim = 1;

            for (int i = 1; i <= 10; i++)
            {
                carpim = i * sayi;
                Console.WriteLine($"{sayi} x {i} = {carpim}");
            }
        }
    }
}
