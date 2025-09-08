using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingresa un número de días: ");
        int dias = int.Parse(Console.ReadLine());

        int semanas = dias / 7; 
        int sobrantes = dias % 7;

        Console.WriteLine($"\nSemanas completas: {semanas}");
        Console.WriteLine($"Días restantes: {sobrantes}");

        if (sobrantes == 0)
        {
            Console.WriteLine("No hay días sobrantes.");
        }
        else
        {
            Console.WriteLine("Estos son los días que sobran después de las semanas completas.");
        }
    }
}
