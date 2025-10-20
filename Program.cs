using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exemplo_dia_da_Semana
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //1º Passo  - Declarar as variaveis
            int diadasemana;

            //2º Passo - Entrada
            Console.Write("Digite um número de 1 a 7: ");
            diadasemana = int.Parse(Console.ReadLine());

            //3º Passo - Saída
            switch (diadasemana)
            { 
                case 1:
                    Console.WriteLine("Hoje é domingo");
                break;

                case 2:
                    Console.WriteLine("Hoje é Segunda-feira");
                    break;
                case 3:
                    Console.WriteLine("Hoje é terça-feira");
                    break;
                case 4:
                    Console.WriteLine("Hoje é Quarta-feira");
                    break;
                case 5:
                    Console.WriteLine("Hoje é Quinta-feira");
                    break;
                case 6:
                    Console.WriteLine("Hoje é Sexta-feira");
                    break;
                case 7:
                    Console.WriteLine("Hoje é Sabado");
                    break;
                default:
                    Console.WriteLine("Você deve digitar um número de 1 a 7!");
                    break;

            }

          

        }
    }
}
