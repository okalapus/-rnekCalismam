using System;

namespace TekVeCiftSayilarinToplami
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("                           -----------------------------Tek ve Çift sayıların toplamı-----------------------------");

            Console.Write("Lütfen bir sayı giriniz : ");

            int sayi = Convert.ToInt32(Console.ReadLine());
            int ciftToplam = 0;
            int tekCarpim = 1;

            for (int i = 1; i <= sayi; i++)
            {
                if (i % 2 == 0)
                {
                    ciftToplam += i;
                }
                if (i % 2 == 1)
                {
                    tekCarpim *= i;
                }
            }
            Console.WriteLine($"Tek sayıların çarpımı : {tekCarpim}");
            Console.WriteLine($"Çift sayıların toplamı : {ciftToplam}");
        }
    }
}
