using System;

class Program
{
    static void Main()
    {
        Console.Write("Quantas maçãs deseja comprar? ");
        int quantidade = int.Parse(Console.ReadLine());

        double preco = (quantidade < 12) ? 0.30 : 0.25;
        double total = quantidade * preco;

        Console.WriteLine($"Valor total da compra: R$ {total:F2}");
    }
}
