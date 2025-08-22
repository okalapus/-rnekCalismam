using System;

namespace BasitMatematikProgrami
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("                  -------------------- Matematik Programı --------------------");

            Console.Write(
                "1-Toplama\n" +
                "2-Çıkarma\n" +
                "3-Çarpma\n" +
                "4-Bölme\n" +
                "Lütfen yapılacak işlemin sayısını giriniz : ");
            string secim = Console.ReadLine();
            switch (secim)
            {
                case "1":
                    Console.Write("Lütfen 1. sayıyı giriniz : ");
                    int sayi1 = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Lütfen 2. sayıyı giriniz : ");
                    int sayi2 = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine($"Sonuç : {sayi1 + sayi2}");

                    break;
                case "2":
                    Console.Write("Lütfen 1. sayıyı giriniz : ");
                    int sayi3 = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Lütfen 2. sayıyı giriniz : ");
                    int sayi4 = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine($"Sonuç : {sayi3 - sayi4}");

                    break;
                case "3":
                    Console.Write("Lütfen 1. sayıyı giriniz : ");
                    int sayi5 = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Lütfen 2. sayıyı giriniz : ");
                    int sayi6 = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine($"Sonuç : {sayi5*sayi6}");
                    break;
                case "4":
                    Console.Write("Lütfen bir sayı giriniz : ");
                    int sayi7 = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Lütfen ikinci sayıyı giriniz : ");
                    int sayi8 = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine(sayi7 == 0 ? "Bir sayı 0'a bölünemez." : $"Sonuç : {sayi7 / sayi8}");

                    break;
                default:
                    Console.WriteLine("\n-------------------------------------");
                    Console.WriteLine("Listede olmayan bir değer girdiniz !");
                    Console.WriteLine("-------------------------------------");
                    break;
            }

        }
    }
}
