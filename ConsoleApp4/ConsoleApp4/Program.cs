using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int i, num, soma = 0;
            for (i = 1; i <= 5; i++)
            {
                Console.WriteLine("Digite o " + i + "º numero:");
                num = int.Parse(Console.ReadLine());
                soma = soma + num;
            }
            Console.WriteLine("\n A soma total dos numero e:" + soma);
        }
    }
}