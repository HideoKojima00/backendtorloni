using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Threading.Tasks;

namespace Basic
{
    public class Pessoa
    {
        public int Numero;
        public string Nome;
        public int Idade;

        public Endereco EnderecoCompleto;

        public Pessoa(Endereco endereco)
        {
            EnderecoCompleto = endereco;
        }

        // Array/Lista de pessoas
        List<Pessoa> peoples = new List<Pessoa>();

        //---------------Felipe----------------//
        Endereco enderecoFe = new Endereco();
        enderecoFe.Logradour
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        A---*-*--*--o = "Sphinx";
        Pessoa fe = new Pessoa(enderecoFe);
        fe.Nome = "Felipe";
        fe.Idade = 17;

        //---------------Gabriely----------------//
        Endereco enderecoGab = new Endereco();
        enderecoGab.Logradouro = "Sphinx";
        Pessoa gab = new Pessoa(enderecoGab);
        gab.Nome = "Gabriely";
        gab.Idade = 17;
        //-----------------------------------//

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

/*
//aluno felipe 
Endereco enderecoFe = new Endereco();
enderecoFe.Logradouro = "Sphinx";
enderecoFe.Numero = 197;
felipe.Curso = "desenvolvimento de sistemas";
Aluno Felipe = new Aluno(enderecoFe);
felipe.RA = "12345";
felipe.NotaFinal = 9.5f;

//aluno gabriely
Endereco enderecoGab = new Endereco();
enderecoGab.Logradouro = "Sphinx";  
enderecoGab.Numero = 198;
gabriely.Curso = "desenvolvimento de sistemas";
Aluno Gabriely = new Aluno(enderecoGab);
gabriely.RA = "67890";
gabriely.NotaFinal = 8.7f;
*/
