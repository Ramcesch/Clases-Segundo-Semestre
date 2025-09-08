using System;

class Program
{
    static void Main()
    {
        Console.Write("¿Cuántas calificaciones deseas ingresar? ");
        int cantidad = int.Parse(Console.ReadLine());

        int contador = 0;
        double suma = 0;

        while (contador < cantidad)
        {
            Console.Write($"Ingresa la calificación {contador + 1}: ");
            double calificacion = double.Parse(Console.ReadLine());

            suma += calificacion;
            contador++;
        }

        double promedio = suma / cantidad;
        Console.WriteLine($"\nEl promedio final es: {promedio:F2}");
    }
}

