using System;

namespace KareCizimi
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //for (int i = 0; i < 20; i++)
            //{
            //    Console.Write("*");
            //}
            //Console.WriteLine();
            //for (int i = 0; i < 20; i++)
            //{


            //    for (int a = 0; a < 19; a++)
            //    {
            //        Console.WriteLine("*                   *");
            //    }

            //}
            //for (int i = 0; i < 20; i++)
            //{
            //    Console.Write("*");
            //}



            //1.Kare İçi Dolu

            //int yildizSayisi = 20;
            //for (int i = 0; i < yildizSayisi; i++)
            //{


            //for (int a = 0; a < yildizSayisi; a++)
            //{
            //    Console.Write("*");
            //}
            //Console.WriteLine();

            int kenarSayisi = 40;
            for (int i = 0; i < kenarSayisi/2; i++)
            {
                Console.Write("* ");

            }
            for (int c = 0; c < kenarSayisi - 2; c++)
            {


                Console.WriteLine();
                Console.Write("*");
                for (int i = 0; i < kenarSayisi - 2; i++)
                {
                    Console.Write(" ");
                }
                Console.Write("*");
            }


            Console.WriteLine();
            for (int i = 0; i < kenarSayisi/2; i++)
            {
                Console.Write("* ");

            }

            //int kenarSayisi = 20;
            //for (int i = 0; i < kenarSayisi; i++)
            //{
            //    for (int a = 0; a < kenarSayisi; a++)
            //    {
            //        Console.Write("*");
            //    }

            //    Console.WriteLine();
            //}
        }
    }
}
