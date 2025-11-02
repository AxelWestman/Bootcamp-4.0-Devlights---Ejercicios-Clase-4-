/*
7. Almacenar en una matriz las tablas del 1 al 9, teniendo en cuenta que en la primera
fila y la primera columna se debe guardar los números (de 0 a 9), estando el cero en
la primera posición (fila 0, columna 0). El resto de los lugares debe ser calculado
usando los números que se dispone, por ejemplo, en la fila 1, calcular 1*1, 1*2, 1*3,
etc. usando las posiciones del array o arreglo. Al finalizar el cálculo, mostrar la matriz
por pantalla.
*/
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int[,] tablasMultiplicacion = new int[10, 10];
        for (int i = 0; i < 10; i++)
        {
            tablasMultiplicacion[0, i] = i;
            tablasMultiplicacion[i, 0] = i;
        }
        for (int i = 1; i < 10; i++)
        {
            for (int j = 1; j < 10; j++)
            {
                int index = tablasMultiplicacion[i, 0] * tablasMultiplicacion[0, j];
                tablasMultiplicacion[i, j] = index;
            }
        }
        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                Console.Write(tablasMultiplicacion[i, j] + "\t");
            }
            Console.WriteLine();
        }
    }
}