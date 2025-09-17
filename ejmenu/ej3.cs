using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese la calificación (0-100): ");
        double calificacion = Convert.ToDouble(Console.ReadLine());

        if (calificacion >= 70)
        {
            Console.WriteLine("Aprobado");
        }
        else if (calificacion >= 50)
        {
            Console.WriteLine("Recuperación");
        }
        else
        {
            Console.WriteLine("Reprobado");
        }
    }
}