using System;

namespace ListaExercicios02
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Exercício 04 - Validação de Senha ===\n");

            // Senha correta definida
            const int senhaCorreta = 1234;

            // Entrada de dados
            Console.Write("Digite a senha: ");
            int senhaDigitada = int.Parse(Console.ReadLine());

            // Verificação
            if (senhaDigitada == senhaCorreta)
            {
                Console.WriteLine("\nACESSO PERMITIDO");
            }
            else
            {
                Console.WriteLine("\nACESSO NEGADO");
            }

            Console.WriteLine("\nPressione qualquer tecla para encerrar...");
            Console.ReadKey();
        }
    }
}
