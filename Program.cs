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

        int[,] mapa =
        {
            { 5, 0, 12, 3 },
            { 8, 15, 2, 0 },
            { 4, 7, 20, 6 }
        };

        Console.WriteLine();
        WypiszNaglowek("Mapa (3 x 4):");
        WypiszDane(mapa);

        Console.WriteLine();
        WypiszNaglowek("Sortowanie bąbelkowe:");
        int[] kopiaBabelkowa = KopiujTablice(zlotoWTurach);
        Console.Write("Przed sortowaniem: ");
        WypiszDane(kopiaBabelkowa);
        SortowanieBabelkowe(kopiaBabelkowa);
        Console.Write("Po sortowaniu: ");
        WypiszDane(kopiaBabelkowa);

        Console.WriteLine();
        WypiszNaglowek("Sortowanie przez wybieranie:");
        int[] kopiaDoWyboru = KopiujTablice(zlotoWTurach);
        Console.Write("Przed sortowaniem: ");
        WypiszDane(kopiaDoWyboru);
        SortowaniePrzezWybieranie(kopiaDoWyboru);
        Console.Write("Po sortowaniu: ");
        WypiszDane(kopiaDoWyboru);

        int[,] dodatkowaMapa =
        {
            { 1, 2, 3, 4 },
            { 5, 6, 7, 8 },
            { 9, 10, 11, 12 }
        };

        Console.WriteLine();
        WypiszNaglowek("Mapa po transpozycji (4 x 3):");
        WypiszDane(Transponuj(mapa));

        WypiszNaglowek("Mapa (3 x 4):");
        WypiszDane(mapa);
        WypiszNaglowek("Dodatkowa mapa (3 x 4):");
        WypiszDane(dodatkowaMapa);
        WypiszNaglowek("Suma macierzy (3 x 4):");
        WypiszDane(DodajMacierze(mapa, dodatkowaMapa));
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

    static void WypiszDane(int[,] dane)
    {
        for (int i = 0; i < dane.GetLength(0); i++)
        {
            for (int j = 0; j < dane.GetLength(1); j++)
                Console.Write($"{dane[i, j],4}");

            Console.WriteLine();
        }
    }

    static int[] KopiujTablice(int[] dane)
    {
        int[] kopia = new int[dane.Length];
        for (int i = 0; i < dane.Length; i++)
            kopia[i] = dane[i];

        return kopia;
    }

    static void SortowanieBabelkowe(int[] dane)
    {
        for (int i = 0; i < dane.Length - 1; i++)
        {
            for (int j = 0; j < dane.Length - 1 - i; j++)
            {
                if (dane[j] > dane[j + 1])
                {
                    int temp = dane[j];
                    dane[j] = dane[j + 1];
                    dane[j + 1] = temp;
                }
            }
        }
    }

    static void SortowaniePrzezWybieranie(int[] dane)
    {
        for (int i = 0; i < dane.Length - 1; i++)
        {
            int indeksMin = i;
            for (int j = i + 1; j < dane.Length; j++)
            {
                if (dane[j] < dane[indeksMin])
                    indeksMin = j;
            }

            if (indeksMin != i)
            {
                int temp = dane[i];
                dane[i] = dane[indeksMin];
                dane[indeksMin] = temp;
            }
        }
    }

    static int[,] Transponuj(int[,] dane)
    {
        int wiersze = dane.GetLength(0);
        int kolumny = dane.GetLength(1);
        int[,] wynik = new int[kolumny, wiersze];

        for (int i = 0; i < wiersze; i++)
        {
            for (int j = 0; j < kolumny; j++)
                wynik[j, i] = dane[i, j];
        }
        return wynik;
    }

    static int[,] DodajMacierze(int[,] a, int[,] b)
    {
        int wiersze = a.GetLength(0);
        int kolumny = a.GetLength(1);

        if (wiersze != b.GetLength(0) || kolumny != b.GetLength(1))
            throw new ArgumentException("Macierze muszą mieć takie same wymiary.");

        int[,] wynik = new int[wiersze, kolumny];
        for (int i = 0; i < wiersze; i++)
        {
            for (int j = 0; j < kolumny; j++)
                wynik[i, j] = a[i, j] + b[i, j];
        }
        return wynik;
    }
}
