using System;

class Program
{
    static void Main()
    {
        int[] zlotoWTurach = { 34, 12, 78, 5, 91, 23, 45, 67, 10, 56 };

        WypiszNaglowek("Raport zadania 1:");
        WypiszDane(zlotoWTurach);
    }

    static void WypiszNaglowek(string tekst)
    {
        Console.WriteLine(tekst);
    }

    static void WypiszDane(int[] dane)
    {
        for (int i = 0; i < dane.Length; i++)
        {
            if (i > 0)
                Console.Write(" ");

            Console.Write(dane[i]);
        }
        Console.WriteLine();
    }
}
