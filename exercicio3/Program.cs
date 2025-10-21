using System;

namespace ListaExercicios02
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Exercício 03 - Tipo de Triângulo ===\n");

            // Entrada dos lados do triângulo
            Console.Write("Informe o valor do primeiro lado: ");
            double lado1 = double.Parse(Console.ReadLine());

            Console.Write("Informe o valor do segundo lado: ");
            double lado2 = double.Parse(Console.ReadLine());

            Console.Write("Informe o valor do terceiro lado: ");
            double lado3 = double.Parse(Console.ReadLine());

            // Verificação se os lados formam um triângulo válido
            if (lado1 < lado2 + lado3 && lado2 < lado1 + lado3 && lado3 < lado1 + lado2)
            {
                // Verificação do tipo de triângulo
                if (lado1 == lado2 && lado2 == lado3)
                {
                    Console.WriteLine("\nTriângulo Equilátero: possui os 3 lados iguais.");
                }
                else if (lado1 == lado2 || lado1 == lado3 || lado2 == lado3)
                {
                    Console.WriteLine("\nTriângulo Isósceles: possui 2 lados iguais.");
                }
                else
                {
                    Console.WriteLine("\nTriângulo Escaleno: possui 3 lados diferentes.");
                }
            }
            else
            {
                Console.WriteLine("\nOs valores informados não formam um triângulo válido!");
            }

            Console.WriteLine("\nPressione qualquer tecla para encerrar...");
            Console.ReadKey();
        }
    }
}
