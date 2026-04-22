using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int i, num = 0, soma = 0, maior = 0;

            for (i = 1; i <= 10; i++)
            {
                Console.WriteLine("Digite o " + i + "º número:");
                num = int.Parse(Console.ReadLine());

                soma = soma + num;

                if (i == 1)
                {
                    maior = num;
                }
                else
                {
                    if (num > maior)
                    {
                        maior = num;
                    }
                }
            }

            Console.WriteLine("A soma total dos números é: " + soma);
            Console.WriteLine("O maior número digitado foi: " + maior);
        }
            }
        }
    