using System;

namespace TryParse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Fiyatı giriniz: ");
            string fiyatGirdisi = Console.ReadLine();

            double fiyat;
            if (double.TryParse(fiyatGirdisi, out fiyat))
            {
                Console.WriteLine($"Fiyat başarılı: {fiyat}");
            }
            else
            {
                Console.WriteLine("Geçersiz fiyat girdiniz!");
            }

        }
    }
}
