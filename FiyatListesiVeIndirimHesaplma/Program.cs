using System;

namespace FiyatListesiVeIndirimHesaplma
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("-----------------------------------------");
            Console.Write("Ürün Fiyatı : ");
            int ürünFiyatı = Convert.ToInt32(Console.ReadLine());
            Console.Write("İndirim Oranı : ");
            int indirimOranı = Convert.ToInt32(Console.ReadLine());

            int indirimToplam = ürünFiyatı * (100 - indirimOranı) / 100;

            Console.WriteLine($"Ürün Fiyatı : {ürünFiyatı.ToString("N")}");
            Console.WriteLine($"Ürün Fiyatı : {ürünFiyatı.ToString("C")}");
            Console.WriteLine($"İndirim Oranı : {(indirimToplam/100).ToString("P")}");
        }
    }
}
