using System;

namespace BasitNotSistemi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("                   ------------------ Not Sistemi ------------------");
            Console.Write("Lütfen sınav sonucunuzu giriniz : ");
            int sonuc = Convert.ToInt32(Console.ReadLine());
            if (sonuc>=0 && sonuc <=100)
            {

            
            if(sonuc >=90)
            {
                Console.WriteLine($"Tebrikler, Notunuz : {sonuc}\nHarf notunuz : A");
            }
            else if (sonuc >= 80)
            {
                Console.WriteLine($"Notunuz : {sonuc}\nHarf notunuz : B");
            }
            else if (sonuc >= 70)
            {
                Console.WriteLine($"Notunuz : {sonuc}\nHarf notunuz : C");
            }
            else if (sonuc >= 60)
            {
                Console.WriteLine($"Notunuz : {sonuc}\nHarf notunuz : D");
            }
            else
            {
                Console.WriteLine($"Notunuz : {sonuc}\nHarf notunuz : F");
            }
            Console.WriteLine("***************************************************");
            }
            else
            {
                Console.WriteLine("Lütfen geçerli bir sayı giriniz.");
            }
        }
    }
}
