using System;

namespace AsalSayiOgrenmeProjesi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("                  ---------------------------- Asal sayı öğrenme programı ----------------------------");
            Console.Write("Lütfen bir sayı giriniz: ");
            int sayi = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"{sayi} sayısına kadar olan asal sayılar: ");

            for (int i = 2; i <= sayi; i++) // 2’den başlıyoruz çünkü 0 ve 1 asal değil
            {
                bool asalMi = true;

                for (int j = 2; j < i; j++) // kendisine kadar bölen arıyoruz
                {
                    if (i % j == 0)
                    {
                        asalMi = false;
                        break;
                    }
                }

                if (asalMi)
                {
                    Console.WriteLine(i);
                }
            }
        }
    }
}
