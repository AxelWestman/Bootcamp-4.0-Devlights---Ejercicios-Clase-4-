/*
2. Dada las edades de 20 personas guardadas en una lista, imprimir por pantalla
cuántos son mayores de edad y cuántos no.
*/
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> edades = new List<int>() { 7, 10, 50, 45, 78, 10, 2, 8, 6, 33, 23, 25, 65, 41, 9, 18, 89, 48, 66, 25 };
        List<int> mayores = new List<int>();
        List<int> menores = new List<int>();

        for (int i = 0; i < edades.Count; i++)
        {
            if (edades[i] >= 18)
            {
                mayores.Add(edades[i]);
            }
            else
            {
                menores.Add(edades[i]);
            }
        }

        int numerosMayores = mayores.Count;
        int numerosMenores = menores.Count;

        Console.WriteLine($"En la lista hay {numerosMayores} personas mayores con las siguientes edades: {string.Join(" | ", mayores)}.");
        Console.WriteLine($"En la lista hay {numerosMenores} personas menores con las siguientes edades: {string.Join(" | ", menores)}.");

    }
}