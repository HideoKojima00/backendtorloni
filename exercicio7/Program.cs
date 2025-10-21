using System;

namespace ListaExercicios02
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Exercício 07 - Menu de Opções ===\n");

            // Exibe o menu
            Console.WriteLine("-------------------------------------------------------");
            Console.WriteLine("            Bem Vindo, Usuário");
            Console.WriteLine("-------------------------------------------------------\n");

            Console.WriteLine("Escolha uma opção no menu abaixo:\n");
            Console.WriteLine("1) Opção 1");
            Console.WriteLine("2) Opção 2");
            Console.WriteLine("3) Opção 3");
            Console.WriteLine("0) Sair");

            // Entrada do usuário
            Console.Write("\nDigite sua opção: ");
            string opcao = Console.ReadLine();

            // Estrutura switch para tratar a escolha
            switch (opcao)
            {
                case "1":
                    Console.WriteLine("\nVocê escolheu a Opção 1.");
                    break;
                case "2":
                    Console.WriteLine("\nVocê escolheu a Opção 2.");
                    break;
                case "3":
                    Console.WriteLine("\nVocê escolheu a Opção 3.");
                    break;
                case "0":
                    Console.WriteLine("\nSaindo do programa...");
                    break;
                default:
                    Console.WriteLine("\nOpção inválida!");
                    break;
            }

            Console.WriteLine("\nPressione qualquer tecla para encerrar...");
            Console.ReadKey();
        }
    }
}
