using System;

class Program
{
    static void Main()
    {
        const int senhaCorreta = 1234;

        Console.Write("Digite a senha: ");
        int senha = int.Parse(Console.ReadLine());

        if (senha == senhaCorreta)
            Console.WriteLine("ACESSO PERMITIDO");
        else
            Console.WriteLine("ACESSO NEGADO");
    }
}
