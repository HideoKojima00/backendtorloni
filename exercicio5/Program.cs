using System;

namespace ListaExercicios02
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Exercício 05 - Cálculo do Valor das Maçãs ===\n");

            // Entrada de dados
            Console.Write("Informe a quantidade de maçãs compradas: ");
            int quantidade = int.Parse(Console.ReadLine());

            double precoUnitario;

            // Estrutura condicional para determinar o preço por unidade
            if (quantidade < 12)
            {
                precoUnitario = 0.30;
            }
            else
            {
                precoUnitario = 0.25;
            }

            // Cálculo do valor total
            double total = quantidade * precoUnitario;

            // Saída de dados
            Console.WriteLine($"\nValor total da compra: R$ {total:F2}");

            Console.WriteLine("\nPressione qualquer tecla para encerrar...");
            Console.ReadKey();
        }
    }
}
