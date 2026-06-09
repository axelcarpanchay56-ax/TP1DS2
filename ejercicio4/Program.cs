using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("Ingrese los kilometros recorridos:");
        string textokilometros = Console.ReadLine();
        double kilometros = double.Parse(textokilometros);


        Console.WriteLine("Ingrese los litros de combustible utilizados:");
        string textolitros = Console.ReadLine();
        double litros = double.Parse(textolitros);

        double consumo = kilometros / litros;

        Console.WriteLine($"El consumo promedio del vehiculo es: {consumo}");
    }
}
