using System;

class Program
{
    static void Main()
    {
        string contraseñaCorrecta = "12345";
        string contraseñaIngresada;

        do
        {
            Console.Write("Ingresa la contraseña: ");
            contraseñaIngresada = Console.ReadLine();

            if (contraseñaIngresada != contraseñaCorrecta)
            {
                Console.WriteLine("Contraseña incorrecta, intenta de nuevo.\n");
            }

        } while (contraseñaIngresada != contraseñaCorrecta);

        Console.WriteLine("¡Contraseña correcta! Bienvenido.");
    }
}

