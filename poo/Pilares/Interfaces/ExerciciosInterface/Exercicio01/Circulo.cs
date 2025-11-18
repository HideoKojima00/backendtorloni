namespace Exercicio01
{
    public class Circulo : IForma
    {
        public float Raio;
        private const float PI = 3.14f;
        Console void CalcularArea()
        {
            Console.WriteLine($"A area do círculo e {PI * Raio * Raio}");// PI * raio * raio
        }
    }
}