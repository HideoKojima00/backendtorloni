using System;

class Program
{
    Console.WriteLine("Executando opção 1");
     Console.WriteLine("Executando opção 2");
     Console.WriteLine("Executando opção 3");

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
                case 1: Opcao1(); break;
                case 2: Opcao2(); break;
                case 3: Opcao3(); break;
                case 0: Console.WriteLine("Encerrando...");
                default: Console.WriteLine("Opção inválida!");


            } while (opcao != 0) ;
        }
}
