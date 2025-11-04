using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MetodoConstrutor
{
    public class Pessoa
    {
        public string nome;
        public int idade;
        public Pessoa(string nome, int idade)
        {
            nome = n; //inicializando o atributo nome com o valor do parametro n
            idade = i; //inicializando o atributo idade com o valor do parametro i
        }

        public void ExibirDados()
        {
            Console.WriteLine($"Nome: {nome}, Idade: {idade}");
        }
    }
}