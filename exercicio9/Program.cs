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
                Console.Clear();
                ExibirMenu();

                Console.Write("\nDigite sua opção: ");
                opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        Opcao1();
                        break;
                    case "2":
                        Opcao2();
                        break;
                    case "3":
                        Opcao3();
                        break;
                    case "0":
                        Sair();
                        break;
                    default:
                        OpcaoInvalida();
                        break;
                }

                if (opcao != "0")
                {
                    Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
                    Console.ReadKey();
                }

            } while (opcao != "0");
        }

        // Função para exibir o menu
        static void ExibirMenu()
        {
            Console.WriteLine("-------------------------------------------------------");
            Console.WriteLine("            Bem Vindo, Usuário");
            Console.WriteLine("-------------------------------------------------------\n");

            Console.WriteLine("Escolha uma opção no menu abaixo:\n");
            Console.WriteLine("1) Opção 1");
            Console.WriteLine("2) Opção 2");
            Console.WriteLine("3) Opção 3");
            Console.WriteLine("0) Sair");
        }

        // Funções para cada opção
        static void Opcao1()
        {
            Console.WriteLine("\nVocê escolheu a Opção 1.");
        }

        static void Opcao2()
        {
            Console.WriteLine("\nVocê escolheu a Opção 2.");
        }

        static void Opcao3()
        {
            Console.WriteLine("\nVocê escolheu a Opção 3.");
        }

        static void Sair()
        {
            Console.WriteLine("\nSaindo do programa...");
        }

        static void OpcaoInvalida()
        {
            Console.WriteLine("\nOpção inválida!");
        }
    }
}
