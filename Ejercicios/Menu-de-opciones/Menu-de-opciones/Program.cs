using System;

class Program
{
    static void Main()
    {
        int opcion;

        do
        {
            Console.WriteLine("\n--- MENÚ DE OPCIONES ---");
            Console.WriteLine("1. Saludar");
            Console.WriteLine("2. Mostrar la fecha actual");
            Console.WriteLine("3. Salir");
            Console.Write("Elige una opción: ");

            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("¡Hola! Espero que estés teniendo un buen día :)");
                    break;

                case 2:
                    Console.WriteLine("La fecha actual es: " + DateTime.Now.ToString("dd/MM/yyyy"));
                    break;

                case 3:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opción no válida, intenta de nuevo.");
                    break;
            }

        } while (opcion != 3);
    }
}

