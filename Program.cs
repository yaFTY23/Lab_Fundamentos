using System;
class Program
{
    static void Main()
    {
        // Versión 2: Promedio Ponderado
        Console.WriteLine("--- Calculadora de Promedios V2 ---");
        Console.Write("Ingrese nota 1 (10%): ");
        double nota1 = double.Parse(Console.ReadLine());
        Console.Write("Ingrese nota 2 (20%): ");
        double nota2 = double.Parse(Console.ReadLine());
        Console.Write("Ingrese nota 3 (30%): ");
        double nota3 = double.Parse(Console.ReadLine());
        Console.Write("Ingrese nota 4 (40%): ");
        double nota4 = double.Parse(Console.ReadLine());
        double promedio = (nota1 * 0.10) + (nota2 * 0.20) + (nota3 * 0.30) +
        (nota4 * 0.40);
        Console.WriteLine($"El promedio ponderado es: {promedio}");
        if (promedio >= 12)
        {
            Console.WriteLine("Estado: Aprobado");
        }
        else
        {
            Console.WriteLine("Estado: Reprobado");
        }
    }
}