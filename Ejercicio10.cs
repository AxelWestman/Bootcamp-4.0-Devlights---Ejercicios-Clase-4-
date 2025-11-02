/*
10. Simulador de atención en ventanilla:
Usar una cola (Queue) para simular la atención de clientes en una ventanilla bancaria.
a. Encolar nombres de clientes.
b. Atender (desencolar) uno por uno hasta que no queden.
c. Mostrar en pantalla quién está siendo atendido y cuántos quedan en la fila.
Hint: usar Enqueue(), Dequeue() y Count.
*/

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var colaClientes = new Queue<string>();
int opcionPrograma = 0;

Console.WriteLine("Bienvenido al simulador de atención en ventanilla bancaria. Elija una opción:");

do
{
    Console.WriteLine("1) Agregar cliente a la cola.");
    Console.WriteLine("2) Atender cliente.");
    Console.WriteLine("3) Mostrar cantidad de clientes en espera.");
    Console.WriteLine("4) Salir.");

    string inputUsuario = Console.ReadLine();
    decimal conversionInputUsuario;
    bool parseInputUsuario = decimal.TryParse(inputUsuario, out conversionInputUsuario);
    bool condicion = conversionInputUsuario % 1 != 0 || parseInputUsuario == false || conversionInputUsuario < 1 || conversionInputUsuario > 4;

    while (condicion)
    {
        Console.WriteLine("Inserte un número entero entre 1 y 4 inclusive:");
        inputUsuario = Console.ReadLine();
        parseInputUsuario = decimal.TryParse(inputUsuario, out conversionInputUsuario);
        condicion = conversionInputUsuario % 1 != 0 || parseInputUsuario == false || conversionInputUsuario < 1 || conversionInputUsuario > 4;
    }

    int conversionEnteroInputUsuario = (int)conversionInputUsuario;

    switch (conversionEnteroInputUsuario)
    {
        case 1:
            Console.WriteLine("Inserte el nombre del cliente a encolar:");
            string nombreCliente = Console.ReadLine();
            decimal asegurarQueEsString;
            bool intentoParseoNombre = decimal.TryParse(nombreCliente, out asegurarQueEsString);
            while (intentoParseoNombre || string.IsNullOrWhiteSpace(nombreCliente))
            {
                Console.WriteLine("Inserte un nombre válido (no números ni vacío):");
                nombreCliente = Console.ReadLine();
                intentoParseoNombre = decimal.TryParse(nombreCliente, out asegurarQueEsString);
            }

            colaClientes.Enqueue(nombreCliente);
            Console.WriteLine($"Cliente '{nombreCliente}' agregado a la cola.");
            Console.WriteLine($"Actualmente hay {colaClientes.Count} clientes en espera.");
            break;
        case 2:
            if (colaClientes.Count == 0)
            {
                Console.WriteLine("No hay clientes en la cola para atender.");
            }
            else
            {
                string clienteAtendido = colaClientes.Dequeue();
                Console.WriteLine($"Atendiendo al cliente: {clienteAtendido}");
                Console.WriteLine($"Quedan {colaClientes.Count} clientes en la cola.");
            }
            break;
        case 3:
            Console.WriteLine($"Actualmente hay {colaClientes.Count} clientes en espera.");
            if (colaClientes.Count > 0)
            {
                Console.WriteLine("Clientes en la cola:");
                foreach (var cliente in colaClientes)
                {
                    Console.WriteLine($"{cliente}");
                }
            }
            break;
        case 4:
            opcionPrograma = 4;
            break;
    }

} while (opcionPrograma != 4);

Console.WriteLine("Gracias por usar el simulador de ventanilla.");
    }
}