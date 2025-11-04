namespace ExerciciosMetododosConstrutores
{
    public class Aluno
    {
        public string Nome;

        public int nota;

        public Aluno()
        {
            Nome = "Aluno sem nome";
            nota = 0;
        }   
        public Aluno(string n, int nt)
        {
            Nome = n;
            nota = nt;
        }
    }
}