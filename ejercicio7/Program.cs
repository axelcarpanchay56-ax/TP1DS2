using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("Ingrese su edad en años:");
        string textoedad = Console.ReadLine();
        int edad = int.Parse(textoedad);

        int dias = edad * 365;

        Console.WriteLine($"Usted ha vivido aproximadamente : {dias}");
    }
}
