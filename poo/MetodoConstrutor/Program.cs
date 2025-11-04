using System.Net.WebSockets;
using MetodoConstrutor;

Pessoa fontes = new Pessoa();
fontes.nome = "Fontes";
fontes.idade = 30;


//system.console.writeline($"o obejeto pessoa que criei e o {fontes.nome} com a idade {fontes.idade}");

System.Console.WriteLine(@$"o obejeto pessoa que criei e o {fontes.nome} com a idade {fontes.idade}");

fontes.nome = "gustavo";

fontes.nome = "henrique";
fontes.ExibirDados();

System.Console.WriteLine($"{fontes.nome}");
