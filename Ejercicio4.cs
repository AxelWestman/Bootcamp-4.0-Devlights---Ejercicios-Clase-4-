/*
4. Crear una variable para guardar los nombres de elementos para una “lista de
supermercado”. Solicitar al usuario que ingrese el nombre de un elemento que va a
comprar en el super y verificar que el elemento esté en la lista. Si no está, agregarlo
e indicar que no estaba. Si está, quitarlo de la lista, y avisar que sí estaba. Al
finalizar mostrar por pantalla los elementos que no compró y los que compró, pero
no estaban en la lista. Si se quiere, mostrar también todos los elementos que el
usuario compró. Para salir el usuario debe ingresar “fin”. 
*/

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> listaSuper = new List<string>() { "pan", "leche", "queso", "avena", "sopa", "agua" };
        List<string> comprasRealizadasPrevistas = new List<string>();
        List<string> comprasRealizadasNoPrevistas = new List<string>();
        string elementoPorComprar = "";
        do
        {
            Console.WriteLine("Ingrese el nombre de un elemento que comprará");
            elementoPorComprar = Console.ReadLine();
            bool existeElemento = listaSuper.Contains(elementoPorComprar);
            if (elementoPorComprar == "fin")
            {
                break;
            }
            else if (existeElemento)
            {
                Console.WriteLine("El elemento estaba en la lista, y se compró, se procederá a sacarlo.");
                comprasRealizadasPrevistas.Add(elementoPorComprar);
                listaSuper.Remove(elementoPorComprar);
            }
            else
            {
                Console.WriteLine("El elemento no estaba en la lista de compras previstas, se procederá a insertarlo en la lista de compras no previstas.");
                comprasRealizadasNoPrevistas.Add(elementoPorComprar);
            }
        } while (elementoPorComprar != "fin");
        Console.WriteLine($"Los elementos provistos que se compraron son: {string.Join(" , ", comprasRealizadasPrevistas)}");
        Console.WriteLine($"Los elementos no provistos que se compraron son: {string.Join(" , ", comprasRealizadasNoPrevistas)}");
        Console.WriteLine($"Los elementos que quedaron en la lista y no se compraron son: {string.Join(" , ", listaSuper)}");
        Console.WriteLine("Hasta la próxima!");
    }
}