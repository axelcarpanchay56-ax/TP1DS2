using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("Ingrese el precio del producto");
        string textoPrecio = Console.ReadLine();
        double precio = double.Parse(textoPrecio);


        Console.WriteLine("Ingrese la cantidad que desea comprar");
        string textoCantidad = Console.ReadLine();
        int cantidad = int.Parse(textoCantidad);

        double total = precio * cantidad;
        Console.WriteLine($"El total de la compra es :{total}");




    }






}