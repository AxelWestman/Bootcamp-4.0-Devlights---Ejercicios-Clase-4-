/*
Ejercicio 11 - Extra - Opcional:
Inventario con múltiples colecciones.
Diseñar un sistema de inventario básico usando distintas colecciones:
a. Un List<string> con los productos disponibles.
b. Un Dictionary<string, int> para registrar el stock de cada producto.
c. Un Stack<string> para llevar el historial de acciones realizadas (agregar, quitar, vender).
d. El programa debe permitir:
   i. Agregar un producto y su cantidad.
   ii. Vender un producto (restando stock).
   iii. Mostrar el inventario actual.
   iv. Mostrar las últimas 3 acciones registradas.
*/

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var listaProductos = new List<string>();
        var stockProductos = new Dictionary<string, int>();
        var historialAcciones = new Stack<string>();

        int opcionPrograma = 0;

        Console.WriteLine("Bienvenido al sistema de inventario básico. Elija una opción:");

        do
        {
            Console.WriteLine("\n1) Agregar producto al inventario.");
            Console.WriteLine("2) Vender producto.");
            Console.WriteLine("3) Mostrar inventario actual.");
            Console.WriteLine("4) Mostrar últimas 3 acciones.");
            Console.WriteLine("5) Salir.");

            string inputUsuario = Console.ReadLine();
            decimal conversionInputUsuario;
            bool parseInputUsuario = decimal.TryParse(inputUsuario, out conversionInputUsuario);
            bool condicion = conversionInputUsuario % 1 != 0 || parseInputUsuario == false || conversionInputUsuario < 1 || conversionInputUsuario > 5;

            while (condicion)
            {
                Console.WriteLine("Inserte un número entero entre 1 y 5 inclusive:");
                inputUsuario = Console.ReadLine();
                parseInputUsuario = decimal.TryParse(inputUsuario, out conversionInputUsuario);
                condicion = conversionInputUsuario % 1 != 0 || parseInputUsuario == false || conversionInputUsuario < 1 || conversionInputUsuario > 5;
            }

            int conversionEnteroInputUsuario = (int)conversionInputUsuario;

            switch (conversionEnteroInputUsuario)
            {
                case 1:
                    Console.WriteLine("Inserte el nombre del producto a agregar:");
                    string nombreProducto = Console.ReadLine();
                    decimal verificarSiEsNumero;
                    bool intentoParseoNombre = decimal.TryParse(nombreProducto, out verificarSiEsNumero);

                    while (intentoParseoNombre || string.IsNullOrWhiteSpace(nombreProducto))
                    {
                        Console.WriteLine("Inserte un nombre válido (no números ni vacío):");
                        nombreProducto = Console.ReadLine();
                        intentoParseoNombre = decimal.TryParse(nombreProducto, out verificarSiEsNumero);
                    }

                    Console.WriteLine($"Inserte la cantidad de '{nombreProducto}' a agregar:");
                    string cantidadString = Console.ReadLine();
                    int cantidadProducto;
                    bool parseCantidad = int.TryParse(cantidadString, out cantidadProducto);

                    while (!parseCantidad || cantidadProducto <= 0)
                    {
                        Console.WriteLine("Inserte una cantidad válida (entero mayor que 0):");
                        cantidadString = Console.ReadLine();
                        parseCantidad = int.TryParse(cantidadString, out cantidadProducto);
                    }

                    if (!listaProductos.Contains(nombreProducto))
                    {
                        listaProductos.Add(nombreProducto);
                        stockProductos.Add(nombreProducto, cantidadProducto);
                    }
                    else
                    {
                        stockProductos[nombreProducto] += cantidadProducto;
                    }

                    historialAcciones.Push($"Agregado: {cantidadProducto} unidades de '{nombreProducto}'");
                    Console.WriteLine($"Producto '{nombreProducto}' agregado/actualizado con éxito.");
                    break;

                case 2:
                    if (listaProductos.Count == 0)
                    {
                        Console.WriteLine("No hay productos en el inventario para vender.");
                        break;
                    }

                    Console.WriteLine("Inserte el nombre del producto que desea vender:");
                    string productoVender = Console.ReadLine();

                    while (string.IsNullOrWhiteSpace(productoVender) || !stockProductos.ContainsKey(productoVender))
                    {
                        Console.WriteLine("Producto no encontrado. Inserte un nombre válido existente:");
                        productoVender = Console.ReadLine();
                    }

                    Console.WriteLine($"Inserte la cantidad de '{productoVender}' a vender:");
                    string cantidadVentaString = Console.ReadLine();
                    int cantidadVenta;
                    bool parseVenta = int.TryParse(cantidadVentaString, out cantidadVenta);

                    while (!parseVenta || cantidadVenta <= 0)
                    {
                        Console.WriteLine("Inserte una cantidad válida (entero mayor que 0):");
                        cantidadVentaString = Console.ReadLine();
                        parseVenta = int.TryParse(cantidadVentaString, out cantidadVenta);
                    }

                    if (stockProductos[productoVender] < cantidadVenta)
                    {
                        Console.WriteLine($"No hay suficiente stock. Stock disponible: {stockProductos[productoVender]} unidades.");
                    }
                    else
                    {
                        stockProductos[productoVender] -= cantidadVenta;
                        historialAcciones.Push($"Vendido: {cantidadVenta} unidades de '{productoVender}'");
                        Console.WriteLine($"Venta realizada correctamente. Quedan {stockProductos[productoVender]} unidades de '{productoVender}'.");

                        if (stockProductos[productoVender] == 0)
                        {
                            listaProductos.Remove(productoVender);
                            stockProductos.Remove(productoVender);
                            Console.WriteLine($"El producto '{productoVender}' se ha agotado y fue eliminado del inventario.");
                        }
                    }
                    break;

                case 3:
                    Console.WriteLine("Inventario actual:");
                    if (listaProductos.Count == 0)
                    {
                        Console.WriteLine("No hay productos registrados.");
                    }
                    else
                    {
                        foreach (var producto in listaProductos)
                        {
                            Console.WriteLine($"- {producto}: {stockProductos[producto]} unidades");
                        }
                    }
                    break;

                case 4:
                    Console.WriteLine("Últimas 3 acciones registradas:");
                    if (historialAcciones.Count == 0)
                    {
                        Console.WriteLine("No hay acciones registradas aún.");
                    }
                    else
                    {
                        int contador = 0;
                        foreach (var accion in historialAcciones)
                        {
                            Console.WriteLine($"• {accion}");
                            contador++;
                            if (contador == 3) break;
                        }
                    }
                    break;

                case 5:
                    opcionPrograma = 5;
                    break;
            }

        } while (opcionPrograma != 5);

        Console.WriteLine("Gracias por usar el sistema de inventario.");
    }
}
