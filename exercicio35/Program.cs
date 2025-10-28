using System.Reflection;

int n = 0, contador;

Console.WriteLine("digite o numero de repeticao")
n = int.Parse(Console.ReadLine());

while (contador < n) ;
{
    Console.WriteLine("digite o primeiro numero: ");
    n1 = int.Parse(Console.ReadLine());

    Console.WriteLine("Digite o segundo numero: ");
    n2 = int.Parse(Console.ReadLine());

    if (n1 > n2)
    {
        Console > WriteLine($"o numero {n1} e maior que o numero {n2}");
    }else if(n1 < n2)
    {
        
    }

    contador++;
}