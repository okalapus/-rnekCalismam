using DövizCevirmeProjesi_Secenekli;
using System;

namespace sadasdsad
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            Dövizler Dövizler = new Dövizler();

            Console.WriteLine("                    *****************Döviz Çevirme Programına Hoş Geldiniz!*****************");
            Console.WriteLine("-----------------");
            Console.WriteLine(" Dolar :   1 \n Euro :    2 \n Sterlin : 3");
            Console.WriteLine("-----------------");
            Console.Write("Lütfen döviz türü seçiniz : ");
            
            int secim = Convert.ToInt32(Console.ReadLine());
            Console.Write("Lütfen çevirmek istediğiniz miktarı giriniz : ");
            double miktar = Convert.ToDouble(Console.ReadLine());
            if (secim == 1)
            {
                double sonuc = miktar / Dövizler.Dolar;
                Console.WriteLine(sonuc +" Kadar dolar");
            }
            else if (secim == 2)
            {
                double sonuc = miktar / Dövizler.Euro;
                Console.WriteLine(sonuc+" Kadar euro");
            }
            else if (secim == 3)
            {
                double sonuc = miktar / Dövizler.Sterlin;
                Console.WriteLine(sonuc+" Kadar sterlin");
            }
            else
            {
                Console.WriteLine("Lütfen geçerli bir döviz türü seçiniz.");
            }

        }

    }
}
