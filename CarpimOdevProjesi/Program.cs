using System;

namespace CarpimOdevProjesi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("                 ---------------------------- Çarpım yeteneğini test et ! ----------------------------");
            Console.Write("Lütfen 1.sayıyı giriniz : ");
            int sayi1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Lütfen 2.sayıyı giriniz : ");
            int sayi2 = Convert.ToInt32(Console.ReadLine());
            Console.Write($"{sayi1} x {sayi2} : ");
            int cevap = Convert.ToInt32(Console.ReadLine());
            int dogruCevap = sayi1 * sayi2;
            if(cevap == dogruCevap)
            {
                Console.WriteLine("Tebrikler ! Cevabınız Doğru !");
            }
            else
            {
                Console.WriteLine("Üzgünüm ! Cevabınız Yanlış ! Doğru Cevap : " + dogruCevap);
            }

        }
    }
}
