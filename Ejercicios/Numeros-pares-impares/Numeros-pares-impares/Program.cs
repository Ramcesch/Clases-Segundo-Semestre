using System;

class Program
{
    static void Main()
    {
        int pares = 0;
        int impares = 0;

        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"Ingresa el número {i}: ");
            int numero = int.Parse(Console.ReadLine());

            if (numero % 2 == 0)
            {
                pares++;
            }
            else
            {
                impares++;
            }
        }

        Console.WriteLine($"\nCantidad de números pares: {pares}");
        Console.WriteLine($"Cantidad de números impares: {impares}");
    }
}
