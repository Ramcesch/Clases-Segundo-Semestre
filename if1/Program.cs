int edad;
Console.Write("dime tu edad: ");
edad = int.Parse(Console.ReadLine());

if (edad >= 18)
{
    Console.WriteLine("eres mayor de edad.");
}
else
{
    Console.WriteLine("eres menor de edad");
}