using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace poo
{
    public class Pessoa3sobrecargas
    {
        Nome = "Desconhecido";
        Idade = 0;
    }

    public Pessoa3sobrecargas(string nome)
        {
            Nome = n; //inicializando o atributo nome com o valor do parametro n
            Idade = 0; //inicializando o atributo idade com o valor padrao 0
        }
    
    public Pessoa3sobrecargas(string nome, int idade)
        {
            Nome = n; //inicializando o atributo nome com o valor do parametro n
            Idade = i; //inicializando o atributo idade com o valor do parametro i
        }
}