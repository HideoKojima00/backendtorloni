using System;

class Program
{
    static void Exercicio1()
    {
        Console.Write("Informe o salário: ");
        double salario = double.Parse(Console.ReadLine());
        Console.Write("Informe o gasto: ");
        double gasto = double.Parse(Console.ReadLine());
        Console.WriteLine(gasto <= salario ? "Gastos dentro do orçamento" : "Orçamento estourado");
    }

    static void Exercicio2()
    {
        Console.Write("Gols do primeiro time: ");
        int t1 = int.Parse(Console.ReadLine());
        Console.Write("Gols do segundo time: ");
        int t2 = int.Parse(Console.ReadLine());
        if (t1 == t2) Console.WriteLine("Empate");
        else Console.WriteLine(t1 > t2 ? "Vitória do primeiro time" : "Vitória do segundo time");
    }

    static void Exercicio3()
    {
        Console.Write("Lado A: "); double a = double.Parse(Console.ReadLine());
        Console.Write("Lado B: "); double b = double.Parse(Console.ReadLine());
        Console.Write("Lado C: "); double c = double.Parse(Console.ReadLine());
        if (a == b && b == c) Console.WriteLine("Equilátero");
        else if (a == b || a == c || b == c) Console.WriteLine("Isósceles");
        else Console.WriteLine("Escaleno");
    }

    static void Exercicio4()
    {
        Console.Write("Digite a senha: ");
        int senha = int.Parse(Console.ReadLine());
        Console.WriteLine(senha == 1234 ? "ACESSO PERMITIDO" : "ACESSO NEGADO");
    }

    static void Exercicio5()
    {
        Console.Write("Quantas maçãs? ");
        int q = int.Parse(Console.ReadLine());
        double preco = q < 12 ? 0.30 : 0.25;
        Console.WriteLine($"Total: R$ {q * preco:F2}");
    }

    static void Exercicio6()
    {
        Console.Write("Média do aluno: ");
        double media = double.Parse(Console.ReadLine());
        Console.Write("Frequência (%): ");
        double freq = double.Parse(Console.ReadLine());

        if (freq < 75)
            Console.WriteLine("Reprovado por falta");
        else if (media >= 7)
            Console.WriteLine("Aprovado!");
        else if (media >= 3)
            Console.WriteLine("Recuperação");
        else
            Console.WriteLine("Reprovado");
    }

    static void Main()
    {
        int opcao;
        do
        {
            Console.WriteLine("\n--- MENU DE EXERCÍCIOS ---");
            Console.WriteLine("1) Exercício 1 - Orçamento");
            Console.WriteLine("2) Exercício 2 - Placar");
            Console.WriteLine("3) Exercício 3 - Triângulo");
            Console.WriteLine("4) Exercício 4 - Senha");
            Console.WriteLine("5) Exercício 5 - Maçãs");
            Console.WriteLine("6) Exercício 6 - Aluno");
            Console.WriteLine("0) Sair");

            Console.Write("Escolha uma opção: ");
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1: Exercicio1(); break;
                case 2: Exercicio2(); break;
                case 3: Exercicio3(); break;
                case 4: Exercicio4(); break;
                case 5: Exercicio5(); break;
                case 6: Exercicio6(); break;
                case 0: Console.WriteLine("Encerrando..."); break;
                default: Console.WriteLine("Opção inválida!"); break;
            }

        } while (opcao != 0);
    }
}
