using System;

namespace YasaGoreOyVermeDurumu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("                ------------------ Oy Durumu Sorgulama ------------------");
            Console.Write("Yaşınızı giriniz : ");
            int yas = Convert.ToInt32(Console.ReadLine());
            
            Console.WriteLine(yas >= 18 ? "Oy kullanabilirsiniz." : "Oy kullanamazsınız.");
        }
    }
}
