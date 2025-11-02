/*
3. Dado una lista de nombres de estudiantes, imprimir el que tenga más letras, y el que
tenga menos letras de todos.
*/
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> nombres = new List<string>() { "Mateo", "Valentina", "Martina", "Julian", "Juan" };

        string nombreMasLetras = "";
        string nombreMenosLetras = "";

        for (int i = 0; i < nombres.Count; i++)
        {
            if (nombreMasLetras == "" && nombreMenosLetras == "")
            {
                nombreMasLetras = nombres[i];
                nombreMenosLetras = nombres[i];
            }
            if (nombres[i].Length > nombreMasLetras.Length)
            {
                nombreMasLetras = nombres[i];
            }
            else if (nombres[i].Length < nombreMenosLetras.Length)
            {
                nombreMenosLetras = nombres[i];
            }
        }

        Console.WriteLine($"El nombre con más letras es '{nombreMasLetras}', teniendo {nombreMasLetras.Length} letras, y el que menos tiene es '{nombreMenosLetras}' con {nombreMenosLetras.Length} letras");

    }
}