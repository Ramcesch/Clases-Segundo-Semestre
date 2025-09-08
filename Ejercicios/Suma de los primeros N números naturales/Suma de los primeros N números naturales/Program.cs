class Program
{
    static void Main()
    {
        int numero;

        Console.Write("Ingrese un número entero positivo: "); 
        numero = int.Parse(Console.ReadLine());

        int suma = 0;
        int i = 1;

        while (i <= numero)
        {
            suma = suma + i;
            i++;
        }

        Console.WriteLine("La suma de los números desde 1 hasta " + numero + " es: " + suma);
    }
}

