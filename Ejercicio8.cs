/*
8. Crear una matriz de 10 x 10, y “esconder” varias ‘X’ en lugares aleatorios (la 
cantidad que el programador decida, pero no más de la mitad de los lugares 
disponibles en la matriz). El usuario deberá ingresar el lugar donde cree que hay una 
X, ingresando la fila y la columna por separado. Informar si acertó o no por cada 
ingreso. Se debe pedir al usuario ingresar valores por tantas X que se haya 
guardado. El usuario tiene 3 intentos para fallar. Al finalizar (Ya sea porque se 
terminaron los 3 intentos, o el jugador acertó todas las X) imprimir por pantalla la 
matriz con sus correspondientes X, mostrando un * donde no haya nada. 
*/

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("Inserta dos valores de 0 a 9 incluido, para encontrar las 'X' en la matriz");
        string[,] matrizHallarX = new string[10, 10]
        {
    {"*", "*", "*", "*", "*", "*", "*", "X", "*", "*"},
    {"*", "X", "*", "*", "*", "*", "*", "*", "*", "*"},
    {"*", "*", "*", "*", "*", "X", "*", "*", "*", "*"},
    {"X", "*", "*", "*", "*", "*", "*", "*", "*", "*"},
    {"*", "*", "*", "*", "*", "*", "X", "*", "*", "*"},
    {"*", "*", "X", "*", "*", "*", "*", "*", "*", "*"},
    {"*", "*", "*", "*", "*", "*", "*", "*", "*", "X"},
    {"*", "*", "*", "*", "X", "*", "*", "*", "*", "*"},
    {"*", "*", "*", "X", "*", "*", "*", "*", "*", "*"},
    {"*", "*", "*", "*", "*", "*", "*", "*", "X", "*"},
        };
        int intentos = 0;
        int aciertos = 0;
        List<int[]> equisEncontradas = new List<int[]>();
        while (intentos < 3 && aciertos < 10)
        {
            Console.WriteLine("Inserte la fila: ");
            string filaNum = Console.ReadLine();
            decimal conversionFilaNum;
            bool parseoFilaNum = decimal.TryParse(filaNum, out conversionFilaNum);
            bool condicion = conversionFilaNum % 1 == 0;
            while (!condicion || parseoFilaNum == false || conversionFilaNum < 0 || conversionFilaNum > 9)
            {
                Console.WriteLine("Valor erroneo, debe insertar un número entero entre 0 y 9: ");
                filaNum = Console.ReadLine();
                parseoFilaNum = decimal.TryParse(filaNum, out conversionFilaNum);
                condicion = conversionFilaNum % 1 == 0;
            }
            int conversionEnteroFilaNum = (int)conversionFilaNum;
            Console.WriteLine("Inserte la columna: ");
            string columnaNum = Console.ReadLine();
            decimal conversionColumnaNum;
            bool parseoColumnaNum = decimal.TryParse(columnaNum, out conversionColumnaNum);
            bool condicionColumnaNum = conversionColumnaNum % 1 == 0;
            while (!condicionColumnaNum || parseoColumnaNum == false || conversionColumnaNum < 0 || conversionColumnaNum > 9)
            {
                Console.WriteLine("Valor erroneo, debe insertar un número entero: ");
                columnaNum = Console.ReadLine();
                parseoColumnaNum = decimal.TryParse(columnaNum, out conversionColumnaNum);
                condicionColumnaNum = conversionColumnaNum % 1 == 0;
            }
            int conversionEnteroColumnaNum = (int)conversionColumnaNum;

            if (matrizHallarX[conversionEnteroFilaNum, conversionEnteroColumnaNum] == "X")
            {
                bool equisEncontrada = false;
                foreach (var posicion in equisEncontradas)
                {
                    if (posicion[0] == conversionEnteroFilaNum && posicion[1] == conversionEnteroColumnaNum)
                    {
                        equisEncontrada = true;
                        break;
                    }
                }
                if (equisEncontrada)
                {
                    Console.WriteLine("Ya se ha encontrado esta 'X' antes, vuelve a intentar, no se pierden intentos.");
                }
                else
                {
                    aciertos += 1;
                    equisEncontradas.Add(new int[] { conversionEnteroFilaNum, conversionEnteroColumnaNum });
                    Console.WriteLine($"Haz hayado una 'X', te quedan por descubrir {10 - aciertos} 'X'.");
                }
            }
            else
            {
                intentos += 1;
                Console.WriteLine($"Has errado, te quedan {3 - intentos} intentos.");
            }

        }
        if (intentos == 3)
        {
            Console.WriteLine("Perdiste! Observa donde estaban las 'X': ");
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    Console.Write(matrizHallarX[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }
        else if (aciertos == 10)
        {
            Console.WriteLine("Ganaste! Observa donde estaban las 'X': ");
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    Console.Write(matrizHallarX[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }
    }
}
