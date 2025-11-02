/*
1. Dado que se tiene almacenado en una lista, los resultados de los últimos 10
exámenes de un alumno, calcular su promedio y mostrar por pantalla las 10 notas de
los exámenes y el promedio resultante*/
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<decimal> notas = new List<decimal>() { 7, 4, 6, 5, 8, 9, 6, 8, 6, 5 };
        decimal notasSumadas = 0;
        decimal promedio = 0;

        for (int i = 0; i < notas.Count; i++)
        {
            notasSumadas += notas[i];
        }

        promedio = notasSumadas / 10;

        Console.WriteLine($"Las notas son: {string.Join(" | ", notas)}, y el promedio es {promedio}");
    }
}