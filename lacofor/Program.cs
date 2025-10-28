//faca um programa que receba 3 numeros ineteiros e imprima na tela
//a somatoria total dos numeros.
//criar um novo projeto chamado exercicio21


int n, resultado = 0;


for (int i = 2; i >= 0; i--)
{
    Console.WriteLine($"rodada com i valendo {i}");
    n = int.Parse(Console.ReadLine());
    resultado += n;
}
Console.WriteLine($"Somatoria total: {resultado}");
