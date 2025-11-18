using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ControleRemotoNamespace
{
    public class ControleRemoto : IControle
    {
        public int NivelVolume = 0;
        public int VolumeMaximo = 0;
        public override void Ligar()
        {
            Console.WriteLine($"");
            
        }

        public override void AumentarVolume()
        {
            if (VolumeMaximo => NivelVolume)
            {
                NivelVolume++;
                Console.WriteLine($"Volume Atual: {NivelVolume}");
            }
            else
            {
                Console.WriteLine($"A TV atingiu o nível máximo {NivelVolume}");
            }
        }
        public override void DiminuirVolume()
        {
            if (NivelVolume == 0)
            {
                Console.WriteLine($"O volumo já está no mínimo {NivelVolume}");
            }
            else
            {
                NivelVolume--;
                Console.WriteLine($"Volume atual: {NivelVolume}");
            }
        }

        public override void Desligar()
        {
            Console.WriteLine($"Desligando a tv ...");
        }
    }

    public interface IControle
    {
    }
}