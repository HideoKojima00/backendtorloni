using System;

namespace ListaExercicios02
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Exercício 02 - Resultado do Jogo de Futebol ===\n");

            // Entrada de dados
            Console.Write("Informe os gols do primeiro time: ");
            int golsTime1 = int.Parse(Console.ReadLine());

            Console.Write("Informe os gols do segundo time: ");
            int golsTime2 = int.Parse(Console.ReadLine());

            // Estrutura condicional para determinar o resultado
            if (golsTime1 > golsTime2)
            {
                Console.WriteLine("\nVitória do primeiro time!");
            }
            else if (golsTime2 > golsTime1)
            {
                Console.WriteLine("\nVitória do segundo time!");
            }
            else
            {
                Console.WriteLine("\nO jogo terminou empatado!");
            }

            Console.WriteLine("\nPressione qualquer tecla para encerrar...");
            Console.ReadKey();
        }
    }
}
