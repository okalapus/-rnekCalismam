using System;

namespace KullaniciBilgileriYazdirmaProjesi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Adınızı giriniz : ");
            string name = Console.ReadLine();

            Console.Write("Soyadınızı giriniz : ");
            string surname = Console.ReadLine();

            Console.Write("Yaşınızı giriniz : ");
            int ageInput = Convert.ToInt32(Console.ReadLine());

            Console.Write("Yaşadığınız şehri giriniz : ");
            string city = Console.ReadLine();
            Console.WriteLine("-------------------------------------------------------------");

            Console.WriteLine($"Merhaba {name} {surname}, {ageInput} yaşındasın ve yaşadığın şehir {city}.");


            Console.WriteLine("-------------------------------------------------------------");
        }
    }
}
