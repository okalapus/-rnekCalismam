using System;

namespace MacSonuMesaji
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("------------------------------------");

            Console.Write("Kendi takımınızın gol sayısı : ");
            int kendiTakimGol = int.Parse(Console.ReadLine());
            Console.Write("Rakip takımınızın gol sayısı : ");
            int rakipTakimGol = int.Parse(Console.ReadLine());
            string sonuc = (kendiTakimGol > rakipTakimGol) ? "Tebrikler kazandınız." :
                           (kendiTakimGol < rakipTakimGol) ? "Maalesef kaybettiniz." : "Oyun berabere bitti.";

            Console.WriteLine(sonuc);
        }
    }
}
