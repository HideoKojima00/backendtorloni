using System;

class Program
{
    static void Main()
    {
        Console.Write("Gols do primeiro time: ");
        int time1 = int.Parse(Console.ReadLine());

        Console.Write("Gols do segundo time: ");
        int time2 = int.Parse(Console.ReadLine());

        if (time1 > time2)
            Console.WriteLine("Vitória do primeiro time!");
        else if (time2 > time1)
            Console.WriteLine("Vitória do segundo time!");
        else
            Console.WriteLine("Empate!");
    }
}
