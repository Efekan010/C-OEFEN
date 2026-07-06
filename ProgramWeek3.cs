using System;

class Program
{
    static void Main()
    {
        string[] namen = { "Ali", "Sara", "Tom" };

        ToonNamen(namen);
    }

    static void ToonNamen(string[] namen)
    {
        foreach (string naam in namen)
        {
            Console.WriteLine(naam);
        }
    }
}
