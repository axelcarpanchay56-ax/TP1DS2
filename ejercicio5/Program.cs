using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("Ingrese la cantidad de horas trabajadas:");
        string textohoras = Console.ReadLine();
        double horas = double.Parse(textohoras);


        Console.WriteLine("Ingrese el valor que se paga por hora:");
        string textovalorhora = Console.ReadLine();
        double valorhora = double.Parse(textovalorhora); 

        double salario = horas * valorhora;

        Console.WriteLine($"El salario total es: {salario}");
    }
}
