    // criacao de variaveis
    string[] nomes = new string[4]; // tamanho e 4 - de 0 a 3
    int[] idades = new int[4];
int opcao = -1, totalAlunos = 0;

//estrutura do menu
do
{
    Console.Clear();
    Console.WriteLine($"1) cadastrar alunos");
    Console.WriteLine($"2) listar alunos");
    Console.WriteLine($"0) sair");
    Console.Write($"digte uma opcao");
    opcao = int.Parse(Console.ReadLine());

    //chamar a funcao correta
switch (opcao)
    {
        case 0:
            Console.WriteLine($"encerrando ...");
            Console.WriteLine($"pressione <Enter> para encerrar ...");
            Console.WriteLine(); //para o sistema e espera o usuario digitar enter
            break;

        case 1:
            cadastrarAluno();
            break;
        case 2:
            ListarAlunos();
            break;
        default:
            Console.WriteLine($"opcao invalida, pressione <Enter> para encerrar ...");
            Console.WriteLine(); // para o sistema e espera o usuario digitar enter
            break;
    }//fim do switch
} while (opcao != 0);


    //============== Funcoes ==============//

    void cadastrarAluno()
    {
        //verificar se tem espaco no array para cadastrar (totalAlunos)
        if (totalAlunos >= 4)
        {
        Console.WriteLine($"o limite de ocupacao foi atingido");
            return;
        }
        //perdir os dados para o usuario (nome,idade)
        Console.WriteLine($"digite o nome do aluno");
        string n = Console.ReadLine();
        Console.WriteLine($"digite a idade de {n}");
        int i = int.Parse(Console.ReadLine());

        //guardar//cadastrar no array
        nomes[totalAlunos] = n;
        idades[totalAlunos] = i;
        totalAlunos++;

        Console.WriteLine($"aluno cadastrado com sucesso");
        Console.WriteLine($"ha {totalAlunos} alunos cadastrados no sistema");
        Console.WriteLine($"pressione <Enter> para continuar");
        Console.WriteLine();//parar o sistema e esperar o usuario dar um <Enter>
    }

    // funcao para exibir os alunos
    void ListarAlunos()
{
    Console.WriteLine();//pula uma linha
    Console.WriteLine($"Resultado: ");

    for (int i = 0; i < nomes.Length; i++)

    {
        Console.WriteLine($" nome: {nomes[i]}");
        Console.WriteLine($" idade: {idades[i]}");
        Console.WriteLine();//pula uma linha
    }
}