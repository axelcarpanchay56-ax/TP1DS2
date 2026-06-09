using System;
class program
{
    static void Main()
    {
        Console.WriteLine("Ingrese el precio del producto");
        string textoprecio = Console.ReadLine();
        double precio = double.Parse(textoprecio);

        Console.WriteLine("Ingrese el porcentaje de descuento:");
        string textoporcentaje = Console.ReadLine();
        double porcentaje = double.Parse(textoporcentaje);

        double descuento = precio * porcentaje / 100;
        double precioFinal = precio - descuento;

        Console.WriteLine($"El precio final es:{precioFinal}");

    }
}
