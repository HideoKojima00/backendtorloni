/*
Console.Clear();
Pessoa joao = new Pessoa();
joao.nome = "João";
joao.Idade = 0;

Console.WriteLine($"{joao.nome} tem {joao.Idade} anos");

joao.Envelhecer(17);

Console.WriteLine($"{joao.nome} tem {joao.Idade} anos");
joao.Envelhecer(-50);
Console.WriteLine($"{joao.nome} tem {joao.Idade} anos");

internal class Pessoa
{

}


*/
using ClassesEObjetos;

Console.WriteLine($"-- Agencia Bancaria --");
Console.WriteLine($"Digite o nome do titular da conta");
string nomeT = Console.ReadLine();

AgenciaBancaria conta = new AgenciaBancaria(nomeT);

Console.WriteLine();
Console.WriteLine($"Bem Vindo {conta,Titular}");
Console.WriteLine($"Saldo inicial: R$ {conta.Saldo:F2}");
Console.WriteLine();

int opcao = 0;
do
{
    Console.WriteLine($"\n Menu");
    Console.WriteLine($"1 - Depositar");
    Console.WriteLine($"2 - Sacar");
    Console.WriteLine($"0 - Sair");

    Console.WriteLine();

    switch (opcao)
        {
        case 1
        console.WriteLine($"Deposito no valor {valor:F2}: R$");
            double deposito = Convert.ToDouble(Console.ReadLine());
            conta.Depositar;
            break;

        case 2
            console.WriteLine($"Digite o valor de saque: R$");
            double deposito = Convert.ToDouble(Console.ReadLine());
            conta.Sacar;

        case 0
            Console.WriteLine($"Saindo...");
            break;

        default:
            Console.WriteLine($"Opção inválida");
    }
}



