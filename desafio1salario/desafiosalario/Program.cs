using System;

class Program
{
    static void Main()
    {
        Console.Write("Informe o salário recebido: ");
        double salario = double.Parse(Console.ReadLine());

        Console.Write("Informe o total gasto: ");
        double gasto = double.Parse(Console.ReadLine());

        if (gasto <= salario)
            Console.WriteLine("Gastos dentro do orçamento");
        else
            Console.WriteLine("Orçamento estourado");
    }
}
