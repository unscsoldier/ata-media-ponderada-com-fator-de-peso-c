using System;

class Program
{
    static void Main()
    {
        double nota1 = double.Parse(Console.ReadLine());
        double nota2 = double.Parse(Console.ReadLine());
        double media = ((nota1*2) + (nota2*3)) / 5;

        Console.WriteLine(media.ToString("F1"));
    }
}