using System;

namespace TekCiftBulmaProjesi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("                        ---------------- Çift mi ? Tek mi ? ----------------");
            Console.Write("Lütfen bir sayı giriniz : ");
            int sayi = Convert.ToInt32(Console.ReadLine());
            if (sayi % 2 == 0)
            {
                Console.WriteLine(sayi + " çift bir sayıdır.");
            }
            else 
            {
                Console.WriteLine(sayi + " tek bir sayıdır.");
            }
        }
    }
}
