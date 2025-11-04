using PrimeiraClasse;
//Carro numero 1
Carro c1 = new Carro();
c1.marca = "lamborghini"
c1.modelo = "Urus";
c1.qtdPortas = 2;
c1.qtdRodas = 4;
c1.Ligar();
c1.Acelerar();
c1.Frear();
c1.Desligar();

//Carro Numero 2
Carro c2 = new Carro();
c1.marca = "chevrolet"
c1.modelo = "Camaro";
c1.qtdPortas = 2;
c1.qtdRodas = 4;

Carro c2 = new Carro();

//Carro numero 2
Console.WriteLine($"Ligando o -------{c2.marca}-------");
Console.WriteLine($"Acelerando {c2.modelo}");
Console.WriteLine($"Freando o {c2.modelo}");
Console.WriteLine($"Desligando o {c2.modelo}");

Console.WriteLine();
Console.WriteLine($"Caracteristicas:");
Console.WriteLine();

Console.WriteLine($"Carro:-------{c1.marca}-------");
Console.WriteLine($"Carro: {c1.marca}");
Console.WriteLine($"Carro: {c1.modelo}");
Console.WriteLine($"Quantidade de potas: {c1.qtdPortas}");

Console.WriteLine($"--------{c2.marca}--------");
Console.WriteLine($"Carro: {c2.marca}");
Console.WriteLine($"Modelo: {c2.modelo}");
Console.WriteLine($"Cor: {c2.modelo}");
Console.WriteLine($"Quantidade de portas: {c2.qtdPortas}");
Console.WriteLine();