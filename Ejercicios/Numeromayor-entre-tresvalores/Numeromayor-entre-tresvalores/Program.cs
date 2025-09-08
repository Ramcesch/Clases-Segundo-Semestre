using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingresa el primer número: ");
        int num1 = int.Parse(Console.ReadLine());

        Console.Write("Ingresa el segundo número: ");
        int num2 = int.Parse(Console.ReadLine());

        Console.Write("Ingresa el tercer número: ");
        int num3 = int.Parse(Console.ReadLine());

        if (num1 > num2 && num1 > num3)
        {
            Console.WriteLine($"El número mayor es: {num1}");
        }
        else if (num2 > num1 && num2 > num3)
        {
            Console.WriteLine($"El número mayor es: {num2}");
        }
        else if (num3 > num1 && num3 > num2)
        {
            Console.WriteLine($"El número mayor es: {num3}");
        }
        else
        {
            Console.WriteLine("Hay números iguales entre los ingresados.");
        }
    }
}
