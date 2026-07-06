using System;

class Persoon
{
    public string Naam;
    public int Leeftijd;
}

class Program
{
    static void Main()
    {
        Persoon persoon = new Persoon();

        Console.Write("Wat is je naam? ");
        persoon.Naam = Console.ReadLine() ?? string.Empty;

        Console.Write("Hoe oud ben je? ");
        persoon.Leeftijd = int.Parse(Console.ReadLine() ?? "0");

        Console.WriteLine();
        Console.WriteLine("Naam: " + persoon.Naam);
        Console.WriteLine("Leeftijd: " + persoon.Leeftijd);
    }
}
