using System;

namespace ÖrnekCalismam
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            PiSayisi piSayisi = new PiSayisi();

            Console.Write("Yarıçap giriniz : ");

            double yaricap = Convert.ToDouble(Console.ReadLine());

            double çevre = PiSayisi.Pi * 2 * yaricap;
            double alan = PiSayisi.Pi * yaricap * yaricap;

            Console.WriteLine("Dairenin çevresi : " + çevre);
            Console.WriteLine("");
            Console.WriteLine("Dairenin Alanı : " + alan);
        }
    }
}
