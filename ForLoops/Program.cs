using System;

namespace ForLoops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("                   ----------------------- Sayıların toplamı ve çarpımı -----------------------");

            Console.Write("Lütfen bir sayı giriniz : ");

            int sayi = Convert.ToInt32(Console.ReadLine());
            int toplam = 0;
            int carpim = 1;

            for (int i = 1; i <= sayi; i++)
            {
                toplam += i;
                carpim *= i;
            }            
            Console.WriteLine($"1'den {sayi} a kadar olan sayıların çarpımı : {carpim} ");
            Console.WriteLine($"1'den {sayi} a kadar olan sayıların toplamı : {toplam} ");
        }
    }
}
