/*
5. Crear una matriz de 5 x 5. Almacenar una ‘I’ en lugares impares y una ‘P’ en lugares
pares. Imprimir la matriz por pantalla
*/
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string[,] matrizParesImpares = new string[5, 5];

        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                int index = i * 5 + j;
                matrizParesImpares[i, j] = (index % 2 == 0) ? "P" : "I";
                Console.Write(matrizParesImpares[i, j] + "\t");
            }
            Console.WriteLine();
        }
    }
}