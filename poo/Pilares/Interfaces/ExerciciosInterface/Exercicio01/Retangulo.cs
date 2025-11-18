namespace Exercicio01
{
    public class Retangulo : IForma
    {
        public float Altura;
        public float Largura;
        public Retangulo()
        {
           Console.WriteLine($"A area do retângulo é: {Altura * Largura}"); 
        }
    }
}