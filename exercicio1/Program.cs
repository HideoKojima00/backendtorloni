using System;

namespace ListaExercicios02
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Exercício 01 - Controle de Orçamento ===\n");

            // Entrada de dados
            Console.Write("Informe o salário recebido: R$ ");
            double salario = double.Parse(Console.ReadLine());

            Console.Write("Informe o total gasto: R$ ");
            double gasto = double.Parse(Console.ReadLine());

            // Estrutura condicional
            if (gasto <= salario)
            {
                Console.WriteLine("\nGastos dentro do orçamento!");
            }
            else
            {
                Console.WriteLine("\nOrçamento estourado!");
            }

            Console.WriteLine("\nPressione qualquer tecla para encerrar...");
            Console.ReadKey();
        }
    }
}
