using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese la calificación (0-100): ");
        int calificacion = Convert.ToInt32(Console.ReadLine());

        switch (calificacion)
        {
            case int n when n >= 70 && n <= 100:
                Console.WriteLine("Aprobado");
                break;
            case int n when n >= 50 && n < 70:
                Console.WriteLine("Recuperación");
                break;
            case int n when n >= 0 && n < 50:
                Console.WriteLine("Reprobado");
                break;
            default:
                Console.WriteLine("Calificación inválida, debe estar entre 0 y 100");
                break;
        }
    }
}