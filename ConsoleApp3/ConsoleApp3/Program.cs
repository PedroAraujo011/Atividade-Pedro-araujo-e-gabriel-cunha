using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num, i;

         Console.WriteLine("Digite o número da tabuada:");
         num = int.Parse(Console.ReadLine());

         for (i = 1; i <= 10; i++)
         {
         Console.WriteLine(i + " x " + num + " = " + (i * num));
          }
        }
    }
}