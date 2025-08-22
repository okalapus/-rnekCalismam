using System;

namespace HavaDurumuTavsiyesi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Sıcaklığı giriniz: ");
            int hava = Convert.ToInt32(Console.ReadLine());

            string tavsiye = (hava >= 30) ? "Hava çok sıcak, su içmeyi unutma!" :
                             (hava >= 20) ? "Hava ılık, dışarı çıkabilirsin." :
                             (hava >= 10) ? "Hava serin, ceket giy." :
                             (hava >= 0) ? "Hava soğuk, kalın giyin." :
                                             "Hava donacak kadar soğuk, dikkatli ol!";

            Console.WriteLine(tavsiye);
        }
    }
}
