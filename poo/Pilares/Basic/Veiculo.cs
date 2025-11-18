using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Basic
{
    public class Veiculo
    {
        public string Marca; //marca do veiculo
        public string Modelo; //modelo do carro
        public int QtdRodas; //quantidade de rodas do veiculo
        public void Ligar()
        {
            Console.WriteLine($"Ligando o veículo"); //avisando que o veiculo está ligando
        }
        public void Desligar()
        {
            Console.WriteLine($"Desligando o veículo"); //avisando que o veiculo está desligando
        }
    }
}