using System;

class Program
{
    static void Main()
    {
        int opcao;
        do
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1) Opção 1");
            Console.WriteLine("2) Opção 2");
            Console.WriteLine("3) Opção 3");
            Console.WriteLine("0) Sair");

            Console.Write("Escolha uma opção: ");
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    Console.WriteLine("Você escolheu a opção 1");
                    break;
                case 2:
                    Console.WriteLine("Você escolheu a opção 2");
                    break;
                case 3:
                    Console.WriteLine("Você escolheu a opção 3");
                    break;
                case 0:
                    Console.WriteLine("Encerrando...");
                    break;
                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

        } while (opcao != 0);
    }
}
