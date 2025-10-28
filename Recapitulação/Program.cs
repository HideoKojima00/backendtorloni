using System;

class Program {
    static void Main() {
        Console.WriteLine("Olá! Qual é o seu nome?");
        string nome = Console.ReadLine();

        Console.WriteLine("Quantos anos você tem?");
        int idade = int.Parse(Console.ReadLine());

        Console.WriteLine($"Prazer, {nome}! Você tem {idade} anos.");
    }
}
