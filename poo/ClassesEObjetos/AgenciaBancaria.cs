using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ClassesEObjetos
{
    public class AgenciaBancaria
    {
        public string Titular;
        public double Saldo;
        public AgenciaBancaria(string Titular, double saldoInicial = 0)
        {
            Titular = Titular;
            Saldo = saldoInicial;
        }

        //metodos
        public void Despositar(double valor)
        {
            if (valor > 0)
            {
                Saldo += valor;
                Console.WriteLine($"O valor depositado deve ser maior que 0.");
            }
            else
            {
                Console.WriteLine($"O valor depositado deve ser maior que 0.");
            }
        }
    }
}