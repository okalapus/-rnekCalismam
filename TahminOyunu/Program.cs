using System;

namespace TahminOyunu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string devam;
            do
            {
                Console.WriteLine("                  ------------------ Sayıyı Tahmin Et ------------------");

                Random random = new Random();
                int rastgeleSayi = random.Next(1, 101);
                int tahmin;
                int denemeSayisi = 0;

                do
                {
                    Console.Write("Tahmininizi giriniz (1-100 arasında) : ");
                    tahmin = Convert.ToInt32(Console.ReadLine());
                    denemeSayisi++;

                    if (tahmin < rastgeleSayi)
                        Console.WriteLine("Daha yüksek bir sayı giriniz.");
                    else if (tahmin > rastgeleSayi)
                        Console.WriteLine("Daha düşük bir sayı giriniz.");

                } while (rastgeleSayi != tahmin);

                Console.WriteLine($"Tebrikler sayıyı {denemeSayisi}. denemede bildiniz!");

                Console.Write("Yeni oyun oynamak ister misiniz? (evet/hayır) : ");
                devam = Console.ReadLine().ToLower();

            } while (devam == "evet");

            Console.WriteLine("Oyun sonlandırıldı. Teşekkürler!");
        }
    }
}
