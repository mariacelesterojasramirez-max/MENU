using System;

class Program
{
    static void Main()
    {
        int opcion;
        do
        {
            Console.WriteLine("\nMenú:");
            Console.WriteLine("1. Saludar");
            Console.WriteLine("2. Mostrar fecha");
            Console.WriteLine("3. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("¡Hola, usuario!");
                    break;
                case 2:
                    Console.WriteLine($"La fecha actual es: {DateTime.Now}");
                    break;
                case 3:
                    Console.WriteLine("Saliendo...");
                    break;
                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }

        } while (opcion != 3);
    }
}

