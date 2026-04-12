using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("--- Calculadora de Promedios V1 ---");
        Console.Write("Ingrese nota 1: "); double n1 =
        double.Parse(Console.ReadLine());
        Console.Write("Ingrese nota 2: "); double n2 =
        double.Parse(Console.ReadLine());
        Console.Write("Ingrese nota 3: "); double n3 =
        double.Parse(Console.ReadLine());
        Console.Write("Ingrese nota 4: "); double n4 =
        double.Parse(Console.ReadLine());
        Console.Write("Ingrese nota 5: "); double n5 =
        double.Parse(Console.ReadLine());
        double promedio = (n1 + n2 + n3 + n4 + n5) / 5;
        Console.WriteLine($"El promedio simple es: {promedio}");
    }
}