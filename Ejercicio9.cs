/*
9. Diccionario de calificaciones: Crear un diccionario donde la clave sea el nombre del 
alumno y el valor sea su nota. El programa debe permitir: 
a.  Agregar alumnos y sus notas. 
b.  Mostrar el promedio general del curso. 
c.  Indicar el alumno con mejor nota y el de peor nota. 
d.  Hint: usar Dictionary<string, double> y recorrer con foreach
*/
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var diccionarioCalificaciones = new Dictionary<string, double>();
int indicePrograma = 0;
Console.WriteLine("Bienvenido al programa para gestionar las calificaciones de los alumnos. Eliga una opción: ");
do
{
    Console.WriteLine("1) Agrar alumno con su nota.");
    Console.WriteLine("2) Mostrar el promedio general del curso.");
    Console.WriteLine("3) Indicar el alumno con mejor nota y el de peor nota.");
    Console.WriteLine("4) Salir.");
    string inputUsuario = Console.ReadLine();
    decimal conversionInputUsuario;
    bool parseInputUsuario = decimal.TryParse(inputUsuario, out conversionInputUsuario);
    bool condicion = conversionInputUsuario % 1 != 0 || parseInputUsuario == false || conversionInputUsuario < 1 || conversionInputUsuario > 4;
    while (condicion)
    {
        Console.WriteLine("Inserte un número entero que se encuentre entre 1 o 4 inclusive.");
        inputUsuario = Console.ReadLine();
        parseInputUsuario = decimal.TryParse(inputUsuario, out conversionInputUsuario);
        condicion = conversionInputUsuario % 1 != 0 || parseInputUsuario == false || conversionInputUsuario < 1 || conversionInputUsuario > 4;
    }
    int conversionEnteroInputUsuario = (int)conversionInputUsuario;
    switch (conversionEnteroInputUsuario)
    {
        case 1:
            Console.WriteLine("Inserte el nombre del alumno: ");
            string nombreAlumno = Console.ReadLine();
            decimal asegurarQueEsString;
            bool intentoParseoNombre = decimal.TryParse(nombreAlumno, out asegurarQueEsString);
            while (intentoParseoNombre)
            {
                Console.WriteLine("Inserte un nombre, no números: ");
                nombreAlumno = Console.ReadLine();
                intentoParseoNombre = decimal.TryParse(nombreAlumno, out asegurarQueEsString);
            }
            Console.WriteLine($"El nombre del alumno es {nombreAlumno}");
            Console.WriteLine("Ahora inserte su calificación: ");
            string notaAlumno = Console.ReadLine();
            double conversionNotaAlumno;
            bool parseoNotaAlumno = double.TryParse(notaAlumno, out conversionNotaAlumno);
            while (!parseoNotaAlumno)
            {
                Console.WriteLine("Valor erróneo, inserte un número: ");
                notaAlumno = Console.ReadLine();
                parseoNotaAlumno = double.TryParse(notaAlumno, out conversionNotaAlumno);
            }
            Console.WriteLine($"La nota es {conversionNotaAlumno}");
            Console.WriteLine($"Se ha agregado al alumno {nombreAlumno} con su respectiva nota: {conversionNotaAlumno}");
            diccionarioCalificaciones.Add(nombreAlumno, conversionNotaAlumno);
            break;
        case 2:
            int cantidadNotas = diccionarioCalificaciones.Count;
            double todasLasNotas = 0;
            foreach (var number in diccionarioCalificaciones)
            {
                todasLasNotas += number.Value;
            }
            double promedio = todasLasNotas / cantidadNotas; 
            Console.WriteLine($"El promedio general del curso es: {promedio}");
            break;
        case 3:
            double alumnoMejorNota = 0;
            string nombreAlumnoMejorNota = "";
            double alumnoPeorNota = 0;
            string nombreAlumnoPeorNota = "";
            foreach (var number in diccionarioCalificaciones)
            {
                if (alumnoMejorNota == 0 && alumnoPeorNota == 0)
                {
                    alumnoMejorNota = number.Value;
                    alumnoPeorNota = number.Value;
                    nombreAlumnoMejorNota = number.Key;
                    nombreAlumnoPeorNota = number.Key;
                }
                else if (number.Value > alumnoMejorNota)
                {
                    alumnoMejorNota = number.Value;
                    nombreAlumnoMejorNota = number.Key;
                }
                else if (number.Value < alumnoPeorNota)
                {
                    alumnoPeorNota = number.Value;
                    nombreAlumnoPeorNota = number.Key;
                }
            }
                Console.WriteLine($"El alumno con mejor nota es {nombreAlumnoMejorNota} con una nota de {alumnoMejorNota}.");
                Console.WriteLine($"El alumno con peor nota es {nombreAlumnoPeorNota} con una nota de {alumnoPeorNota}.");
            break;
        case 4:
            indicePrograma = 4;
            break;
    }

} while (indicePrograma != 4);
Console.WriteLine("Hasta la próxima!");
    }
}
