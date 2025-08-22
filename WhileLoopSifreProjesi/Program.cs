using System;

namespace WhileLoopSifreProjesi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("                 --------------------- Kullanıcı giriş ekranı ---------------------");
            string userName, password;
            string actualUserName = "enes";
            string actualPassword = "12345";

            do
            {
                Console.Write("Kullancı adı : ");
                userName = Console.ReadLine();
                Console.Write("Şifre : ");
                password = Console.ReadLine();
            }

            while (password != actualPassword || userName != actualUserName);
            Console.WriteLine("Giriş başarılı!");


        }
    }
}
