using System;

namespace ListaExercicios02
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Exercício 06 - Situação do Aluno ===\n");

            // Entrada de dados
            Console.Write("Informe a média do aluno (0 a 10): ");
            double media = double.Parse(Console.ReadLine());

            Console.Write("Informe a frequência do aluno em %: ");
            double frequencia = double.Parse(Console.ReadLine());

            // Avaliação da frequência
            if (frequencia < 75)
            {
                Console.WriteLine("\nAluno reprovado por falta de frequência.");
            }
            else
            {
                // Avaliação da média
                if (media >= 7)
                {
                    Console.WriteLine("\nAluno aprovado!");
                }
                else if (media >= 3 && media < 7)
                {
                    Console.WriteLine("\nAluno em recuperação.");
                }
                else
                {
                    Console.WriteLine("\nAluno reprovado.");
                }
            }

            Console.WriteLine("\nPressione qualquer tecla para encerrar...");
            Console.ReadKey();
        }
    }
}
