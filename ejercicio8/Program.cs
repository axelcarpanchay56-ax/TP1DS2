using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("Ingrese el primer puntaje:");
        string textoprimer = Console.ReadLine();
        int primer = int.Parse(textoprimer);


        Console.WriteLine("Ingrese el segundo puntaje:");
        string textosegundo = Console.ReadLine();
        int segundo = int.Parse(textosegundo);

        Console.WriteLine("Ingrese el tercer puntaje:");
        string textotercer = Console.ReadLine();
        int tercer = int.Parse(textotercer);


        int total = primer + segundo + tercer;

        Console.WriteLine($"El puntaje total del jugador es:{total}");
    }
}
