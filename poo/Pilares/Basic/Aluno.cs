using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Basic
{
    public class Aluno : Pessoa
    {
        public Aluno(Endereco endereco) : base(endereco)
        {
        }
        public string RA;

        public float NotaFinal;

        public string Curso;

    }
}