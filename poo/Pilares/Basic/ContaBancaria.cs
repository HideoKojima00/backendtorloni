using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ContaBancariaNamespace
{
    public abstract class ContaBancaria
    {
        public float Saldo = 0;
        public abstract void Depositar(float valor);
        public abstract void Sacar(float valor);
            
        
    }
}