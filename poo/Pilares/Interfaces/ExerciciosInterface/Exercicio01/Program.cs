//retangulo
using Exercicio01;

Console.WriteLine($"bem vindo ao programa de cálculo de Geometria :D");
Console.WriteLine();

Console.WriteLine($"Vamos calcular o retangulo");

//Altura e Largura
Console.Write($"Digite a largura do retângulo: ");
float l = float.Parse(Console.ReadLine()!);
Console.Write($"Digite a altura do retângulo: ");
float a = float.Parse(Console.ReadLine()!);

Retangulo retangulo = new Retangulo();
retangulo.Largura = l;
retangulo.Altura = a;
retangulo.CalcularArea();

//circulo
Console.WriteLine();
Console.WriteLine($"Informe os dados do círculo");
Console.Write($"Informe o raio do círculo: ");
float r = float.Parse(Console.ReadLine()!);

Circulo circulo = new Circulo();
circulo.Raio = r;
circulo.CalcularArea();

Console.WriteLine();
Console.WriteLine($"Obrigado por utilizar nosso programa!");
Console.WriteLine();