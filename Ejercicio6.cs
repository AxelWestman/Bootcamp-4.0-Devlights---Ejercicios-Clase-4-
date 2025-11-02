/*
6. Se tiene una matriz de 5x7, donde 5 representa la semana de un mes y 7 los días de 
la semana. La estructura es para registrar la temperatura diaria de una cabina de 
pago, estos oscilan entre los 7 y 38 grados. Deberá llenar la matriz de forma 
aleatoria para el mes de mayo donde el primer día inicia en lunes y el último (31) se 
ubica en el miércoles (la matriz puede ser inicializada con valores aleatorios desde el 
principio del programa, no es necesario pedir los valores al usuario para cada 
posición). Se nos pide hacer lo siguiente: 
a.  Obtener la temperatura más alta y baja de la semana y que día se produjo 
(lunes, martes, etc.) 
b.  Promedio de temperatura de la semana. 
c.  Temperatura más alta del mes y su día. 
*/
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        decimal[,] matrizTemperaturas = new decimal[5, 7]
{
{ 10, 12, 18, 25, 22, 28, 36},
{ 12, 35, 23, 20, 18, 23, 9},
{ 7, 13, 16, 19, 17, 31, 32},
{ 28, 10, 30, 27, 29, 9, 7},
{ 11, 9, 14, 15, 24, 29, 30},
};

        int numeroDiaDelMes = 0;
        List<string> nombreDiasCalurosos = new List<string>();
        List<string> nombreDiasMenosCalurosos = new List<string>();
        decimal tempMasAltaMes = 0;
        string nombreDiatempMasAltaMes = "";

        for (int i = 0; i < 5; i++)
        {
            decimal temperaturaMasAlta = 0;
            decimal temperaturaMasBaja = 0;
            decimal pilaNumeros = 0;
            for (int j = 0; j < 7; j++)
            {
                if (matrizTemperaturas[i, j] > tempMasAltaMes)
                {
                    tempMasAltaMes = matrizTemperaturas[i, j];
                    switch (j)
                    {
                        case 0:
                            nombreDiatempMasAltaMes = "Lunes";
                            break;
                        case 1:
                            nombreDiatempMasAltaMes = "Martes";
                            break;
                        case 2:
                            nombreDiatempMasAltaMes = "Miercoles";
                            break;
                        case 3:
                            nombreDiatempMasAltaMes = "Jueves";
                            break;
                        case 4:
                            nombreDiatempMasAltaMes = "Viernes";
                            break;
                        case 5:
                            nombreDiatempMasAltaMes = "Sábado";
                            break;
                        case 6:
                            nombreDiatempMasAltaMes = "Domingo";
                            break;
                    }
                }
                //Console.WriteLine(matrizTemperaturas.GetLength(1));
                //Console.Write(matrizTemperaturas[i, j] + "\t");
                if (temperaturaMasAlta == 0 && temperaturaMasBaja == 0)
                {
                    temperaturaMasAlta = matrizTemperaturas[i, j];
                    temperaturaMasBaja = matrizTemperaturas[i, j];

                    nombreDiasCalurosos.Add("Lunes");
                    nombreDiasMenosCalurosos.Add("Lunes");
                }
                else if (matrizTemperaturas[i, j] > temperaturaMasAlta)
                {
                    temperaturaMasAlta = matrizTemperaturas[i, j];
                    switch (j)
                    {
                        case 0:
                            nombreDiasCalurosos[i] = "Lunes";
                            break;
                        case 1:
                            nombreDiasCalurosos[i] = "Martes";
                            break;
                        case 2:
                            nombreDiasCalurosos[i] = "Miercoles";
                            break;
                        case 3:
                            nombreDiasCalurosos[i] = "Jueves";
                            break;
                        case 4:
                            nombreDiasCalurosos[i] = "Viernes";
                            break;
                        case 5:
                            nombreDiasCalurosos[i] = "Sábado";
                            break;
                        case 6:
                            nombreDiasCalurosos[i] = "Domingo";
                            break;
                    }
                }
                else if (matrizTemperaturas[i, j] < temperaturaMasBaja)
                {
                    temperaturaMasBaja = matrizTemperaturas[i, j];
                    switch (j)
                    {
                        case 0:
                            nombreDiasMenosCalurosos[i] = "Lunes";
                            break;
                        case 1:
                            nombreDiasMenosCalurosos[i] = "Martes";
                            break;
                        case 2:
                            nombreDiasMenosCalurosos[i] = "Miercoles";
                            break;
                        case 3:
                            nombreDiasMenosCalurosos[i] = "Jueves";
                            break;
                        case 4:
                            nombreDiasMenosCalurosos[i] = "Viernes";
                            break;
                        case 5:
                            nombreDiasMenosCalurosos[i] = "Sábado";
                            break;
                        case 6:
                            nombreDiasMenosCalurosos[i] = "Domingo";
                            break;
                    }
                }

                pilaNumeros += matrizTemperaturas[i, j];
                //Console.WriteLine(temperaturaMasAlta);
                //Console.WriteLine(temperaturaMasBaja);
                if (j == 6)
                {
                    Console.WriteLine($"En la semana {i + 1}, el día {nombreDiasCalurosos[i]} fue el mas caluroso con {temperaturaMasAlta} grados, y el día {nombreDiasMenosCalurosos[i]} fue el que menos calor hubo, con {temperaturaMasBaja} grados.");
                    Console.WriteLine($"El promedio de la temperatura de la semana es {pilaNumeros / 7}");
                }
                if (numeroDiaDelMes < 30)
                {
                    numeroDiaDelMes++;
                    //Console.WriteLine(numeroDiaDelMes);
                }
                else
                {
                    Console.WriteLine($"En la semana {i + 1}, el día {nombreDiasCalurosos[i]} fue el mas caluroso con {temperaturaMasAlta} grados, y el día {nombreDiasMenosCalurosos[i]} fue el que menos calor hubo, con {temperaturaMasBaja} grados.");
                    Console.WriteLine($"El promedio de la temperatura de la semana es {pilaNumeros / 3}");
                    break;
                }
            }
            //Console.WriteLine();

        }


        Console.WriteLine($"El día mas caluroso del mes hubo {tempMasAltaMes} grados y fue un {nombreDiatempMasAltaMes}.");

    }
}