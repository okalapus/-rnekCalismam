using System;

namespace MaasFormatiProjesi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("-------------------------------------------");
            Console.Write("Maaşınızı giriniz : ");
            double maas = double.Parse(Console.ReadLine());

            Console.WriteLine("Normal format (N): " + maas.ToString("N"));
            Console.WriteLine("Ondalık format (F2): " + maas.ToString("F2"));
            Console.WriteLine("Para formatı (C): " + maas.ToString("C"));         
            Console.WriteLine("Bilimsel gösterim (E2): " + maas.ToString("E2"));


        }
    }
}
