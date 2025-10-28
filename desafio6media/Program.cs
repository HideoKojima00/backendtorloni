using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite a média do aluno: ");
        double media = double.Parse(Console.ReadLine());

        Console.Write("Digite a frequência do aluno (%): ");
        double frequencia = double.Parse(Console.ReadLine());

        if (frequencia < 75)
        {
            Console.WriteLine("Aluno reprovado por falta.");
        }
        else
        {
            if (media >= 7)
                Console.WriteLine("Aluno aprovado!");
            else if (media >= 3)
                Console.WriteLine("Aluno em recuperação.");
            else
                Console.WriteLine("Aluno reprovado por nota.");
        }
    }
}
