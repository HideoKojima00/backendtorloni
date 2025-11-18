using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TheBasics
{
    public class Pessoa
    {
        public string Nome;
        public int Idade;
        public string Logradouro;
        public string Complemento;
        public string Cidade;
        public string Estado;

        public void Falar()
        {
            System.Console.WriteLine($"Ola, eu sou o {Nome} e tenho {Idade} anos.");
        }
        public void Envelhecer()
        {
            Idade++;
        }
    }
}