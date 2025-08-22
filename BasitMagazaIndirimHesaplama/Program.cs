using System;

namespace BasitMagazaIndirimHesaplama
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Alışveriş tutarınızı giriniz : ");
            int tutar = Convert.ToInt32(Console.ReadLine());
            Console.Write("-------------------"+
                "\n1-Normal Müşteri" +
                "\n2-VIP Müşteri" +
                "\n-------------------" +
                "\nMüşteri türünü seçiniz :");
            double musteriTuru = Convert.ToDouble(Console.ReadLine());
            if (tutar >= 100)
            {
                if (musteriTuru == 1)
                {
                    double sonuc = tutar * 0.95;
                    Console.WriteLine($"Ödeyeceğiniz tutar : {sonuc}");
                }
                else if (musteriTuru == 2)
                {
                    double sonuc = tutar * 0.90;
                    Console.WriteLine($"Ödeyeceğiniz tutar : {sonuc}");
                }
                else
                {
                    Console.WriteLine("Geçersiz müşteri türü.");
                }
            }
            else
            {
                Console.WriteLine($"Ödeyeceğiniz tutar : {tutar}");
            }
           
        }
    }
}
