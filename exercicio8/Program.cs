using System;

namespace ListaExercicios02
{
    class Program
    {
        static void Main(string[] args)
        {
            string opcao;

            do
            {
                Console.Clear(); // Limpa a tela a cada repetição
                Console.WriteLine("-------------------------------------------------------");
                Console.WriteLine("            Bem Vindo, Usuário");
                Console.WriteLine("-------------------------------------------------------\n");

                Console.WriteLine("Escolha uma opção no menu abaixo:\n");
                Console.WriteLine("1) Opção 1");
                Console.WriteLine("2) Opção 2");
                Console.WriteLine("3) Opção 3");
                Console.WriteLine("0) Sair");

                Console.Write("\nDigite sua opção: ");
                opcao = Console.ReadLine();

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

                if (opcao != "0")
                {
                    Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
                    Console.ReadKey();
                }

            } while (opcao != "0");
        }
    }
}
