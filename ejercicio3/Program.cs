using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("Ingrese la distancia recorrida:");
        string textodistancia = Console.ReadLine();
        double distancia = double.Parse(textodistancia);


        Console.WriteLine("Ingrese el tiempo empleado en horas:");
        string textotiempo = Console.ReadLine();
        double tiempo = double.Parse(textotiempo);

        double velocidad = distancia / tiempo;

        Console.WriteLine($"La velocidad promedio es: {velocidad}");
    }
}