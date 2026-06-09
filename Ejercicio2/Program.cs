using System;
class program
{
    static void Main()
    {
        Console.WriteLine("Ingrese el largo del Terreno: ");
        string textolargo = Console.ReadLine();
        double largo = double.Parse(textolargo);

        Console.WriteLine("Ingrese el ancho del terreno");
        string textoancho = Console.ReadLine();
        double ancho = double.Parse(textoancho);

        double perimetro = 2 * (largo + ancho);

        Console.WriteLine($"El perimetro del terreno es: {perimetro}");





    }










}