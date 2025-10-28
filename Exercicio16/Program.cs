using System.ComponentModel.Design.Serialization;

string cargo;
double salario, salraio2;

Console.WriteLine("--------------------")
Console.WriteLine("ecolha um dos cargos");
Console.WriteLine("producao");
Console.WriteLine("administrativo");
Console.WriteLine("diretoria");

cargo = Console.ReadLine();

Console.WriteLine("digite o seu salario"());
salario = double.Parse(Console.ReadLine());

if (cargo == "producao")
{
    salario = salario * 1.065;
}
else if (cargo == "administrativo")
{
    salraio2 = salario * 1.075;
}
else if (cargo == "diretoria")
{
    salraio2 = salario * 1.12;
}


Console.WriteLine($"seu novo salario e : {salario2}");