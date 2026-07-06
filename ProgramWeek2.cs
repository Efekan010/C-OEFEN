using System;

class Program
{
    static void Main()
    {
        Console.Write("Voer een getal in: ");
        int getal = int.Parse(Console.ReadLine());

        if (getal % 2 == 0)
        {
            Console.WriteLine("Het getal is even.");
        }
        else
        {
            Console.WriteLine("Het getal is oneven.");
        }

        Console.WriteLine("\nTafel van " + getal);

        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine(getal + " x " + i + " = " + (getal * i));
        }
    }
}
