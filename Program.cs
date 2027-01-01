using System;

class Program
{
    static void Main()
    {
        int[] zlotoWTurach = { 34, 12, 78, 5, 91, 23, 45, 67, 10, 56 };

        WypiszNaglowek("Raport zadania 1:");
        WypiszDane(zlotoWTurach);

        Console.WriteLine("Suma: " + ObliczSume(zlotoWTurach));
        Console.WriteLine("Średnia: " + ObliczSrednia(zlotoWTurach));
        Console.WriteLine("Maksimum: " + ZnajdzMaksimum(zlotoWTurach));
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

    static int ObliczSume(int[] dane)
    {
        if (dane.Length == 0)
            return 0;

        int suma = 0;
        foreach (int liczba in dane)
            suma += liczba;

        return suma;
    }

    static double ObliczSrednia(int[] dane)
    {
        if (dane.Length == 0)
            throw new ArgumentException("Pusta tablica nie ma średniej.");

        return (double)ObliczSume(dane) / dane.Length;
    }

    static int ZnajdzMaksimum(int[] dane)
    {
        if (dane.Length == 0)
            throw new ArgumentException("Pusta tablica nie ma maksimum.");

        int maksimum = dane[0];
        for (int i = 1; i < dane.Length; i++)
        {
            if (dane[i] > maksimum)
                maksimum = dane[i];
        }
        return maksimum;
    }
}
