using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exercicio01
{
    public class Carro : Veiculo
    {
        // Sobrecrita de método Acelerar
        public override void Acelerar()
        {
            Console.WriteLine($"Vrum Vrum");
        }
    }
}