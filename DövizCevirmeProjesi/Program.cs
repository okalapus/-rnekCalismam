using System;

namespace DövizCevirmeProjesi
{
    public class Program
    {
        static void Main(string[] args)
        {
            Döviz dövizler = new Döviz();

            Console.WriteLine("                    *****************Döviz Çevirme Programına Hoş Geldiniz!*****************");
            Console.WriteLine();
            Console.Write("Tl sayısı giriniz : ");
            double tl = Convert.ToDouble(Console.ReadLine());
            double sonuc =  tl / dövizler.Dolar ;
            Console.WriteLine("Döviz Çevirme Sonucu : " + sonuc + " Dolar");
        }
    }
}
