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
                        Exercicio1();
                        break;
                    case "2":
                        Exercicio2();
                        break;
                    case "3":
                        Exercicio3();
                        break;
                    case "4":
                        Exercicio4();
                        break;
                    case "5":
                        Exercicio5();
                        break;
                    case "6":
                        Exercicio6();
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

        static void ExibirMenu()
        {
            Console.WriteLine("-------------------------------------------------------");
            Console.WriteLine("      Menu Principal - Exercícios 1 a 6");
            Console.WriteLine("-------------------------------------------------------\n");

            Console.WriteLine("Escolha um exercício:\n");
            Console.WriteLine("1) Exercício 1 - Gastos vs Salário");
            Console.WriteLine("2) Exercício 2 - Placar de Futebol");
            Console.WriteLine("3) Exercício 3 - Tipo de Triângulo");
            Console.WriteLine("4) Exercício 4 - Validação de Senha");
            Console.WriteLine("5) Exercício 5 - Cálculo do Valor das Maçãs");
            Console.WriteLine("6) Exercício 6 - Média e Frequência do Aluno");
            Console.WriteLine("0) Sair");
        }

        // Funções dos exercícios
        static void Exercicio1()
        {
            Console.WriteLine("\n=== Exercício 1 ===");
            Console.Write("Informe o salário recebido: R$ ");
            double salario = double.Parse(Console.ReadLine());

            Console.Write("Informe o total gasto: R$ ");
            double gasto = double.Parse(Console.ReadLine());

            if (gasto <= salario)
                Console.WriteLine("Gastos dentro do orçamento!");
            else
                Console.WriteLine("Orçamento estourado!");
        }

        static void Exercicio2()
        {
            Console.WriteLine("\n=== Exercício 2 ===");
            Console.Write("Gols do time 1: ");
            int time1 = int.Parse(Console.ReadLine());

            Console.Write("Gols do time 2: ");
            int time2 = int.Parse(Console.ReadLine());

            if (time1 > time2)
                Console.WriteLine("Vitória do primeiro time!");
            else if (time2 > time1)
                Console.WriteLine("Vitória do segundo time!");
            else
                Console.WriteLine("Empate!");
        }

        static void Exercicio3()
        {
            Console.WriteLine("\n=== Exercício 3 ===");
            Console.Write("Lado 1: ");
            double l1 = double.Parse(Console.ReadLine());
            Console.Write("Lado 2: ");
            double l2 = double.Parse(Console.ReadLine());
            Console.Write("Lado 3: ");
            double l3 = double.Parse(Console.ReadLine());

            if (l1 < l2 + l3 && l2 < l1 + l3 && l3 < l1 + l2)
            {
                if (l1 == l2 && l2 == l3)
                    Console.WriteLine("Triângulo Equilátero");
                else if (l1 == l2 || l1 == l3 || l2 == l3)
                    Console.WriteLine("Triângulo Isósceles");
                else
                    Console.WriteLine("Triângulo Escaleno");
            }
            else
            {
                Console.WriteLine("Não forma um triângulo válido!");
            }
        }

        static void Exercicio4()
        {
            Console.WriteLine("\n=== Exercício 4 ===");
            const int senhaCorreta = 1234;
            Console.Write("Digite a senha: ");
            int senha = int.Parse(Console.ReadLine());

            if (senha == senhaCorreta)
                Console.WriteLine("ACESSO PERMITIDO");
            else
                Console.WriteLine("ACESSO NEGADO");
        }

        static void Exercicio5()
        {
            Console.WriteLine("\n=== Exercício 5 ===");
            Console.Write("Quantidade de maçãs compradas: ");
            int qtd = int.Parse(Console.ReadLine());

            double preco = qtd < 12 ? 0.30 : 0.25;
            double total = qtd * preco;

            Console.WriteLine($"Valor total da compra: R$ {total:F2}");
        }

        static void Exercicio6()
        {
            Console.WriteLine("\n=== Exercício 6 ===");
            Console.Write("Média do aluno: ");
            double media = double.Parse(Console.ReadLine());
            Console.Write("Frequência (%): ");
            double freq = double.Parse(Console.ReadLine());

            if (freq < 75)
                Console.WriteLine("Aluno reprovado por falta de frequência.");
            else if (media >= 7)
                Console.WriteLine("Aluno aprovado!");
            else if (media >= 3)
                Console.WriteLine("Aluno em recuperação.");
            else
                Console.WriteLine("Aluno reprovado.");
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
