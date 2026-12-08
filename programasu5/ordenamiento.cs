using System;
using System.Collections.Generic;

class Estudiante
{
    public string Nombre { get; set; } = "";
    public double Calificacion { get; set; }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== PROGRAMA 1: ORDENAMIENTO Y ESTADISTICAS DE CALIFICACIONES ===");
        int cantidad = LeerEntero("Cantidad de estudiantes: ", 1, 500);
        List<Estudiante> estudiantes = new List<Estudiante>();

        for (int i = 0; i < cantidad; i++)
        {
            Console.Write($"\nNombre del estudiante {i + 1}: ");
            string nombre = Console.ReadLine() ?? "";
            while (string.IsNullOrWhiteSpace(nombre))
            {
                Console.Write("El nombre no puede quedar vacio. Intente nuevamente: ");
                nombre = Console.ReadLine() ?? "";
            }

            double calificacion = LeerDouble("Calificacion (0 a 100): ", 0, 100);
            estudiantes.Add(new Estudiante { Nombre = nombre.Trim(), Calificacion = calificacion });
        }

        Console.WriteLine("\nLista original:");
        Mostrar(estudiantes);

        Console.WriteLine("\n1. Menor a mayor\n2. Mayor a menor");
        int opcion = LeerEntero("Seleccione el orden: ", 1, 2);
        long comparaciones = 0, intercambios = 0;
        Burbuja(estudiantes, opcion == 1, ref comparaciones, ref intercambios);

        Console.WriteLine("\nLista ordenada:");
        Mostrar(estudiantes);
        Console.WriteLine($"\nComparaciones: {comparaciones}");
        Console.WriteLine($"Intercambios: {intercambios}");
        Console.WriteLine("\nPromedio del grupo: " + Promedio(estudiantes).ToString("F2"));
        Console.WriteLine("\nPresione una tecla para salir.");
        Console.ReadKey();
    }

    // Bubble Sort: intercambia registros completos para conservar nombre y calificacion.
    static void Burbuja(List<Estudiante> datos, bool ascendente, ref long comparaciones, ref long intercambios)
    {
        for (int i = 0; i < datos.Count - 1; i++)
        {
            bool huboCambio = false;
            for (int j = 0; j < datos.Count - 1 - i; j++)
            {
                comparaciones++;
                bool desordenados = ascendente
                    ? datos[j].Calificacion > datos[j + 1].Calificacion
                    : datos[j].Calificacion < datos[j + 1].Calificacion;

                if (desordenados)
                {
                    Estudiante temporal = datos[j];
                    datos[j] = datos[j + 1];
                    datos[j + 1] = temporal;
                    intercambios++;
                    huboCambio = true;
                }
            }
            if (!huboCambio) break;
        }
    }

    static void Mostrar(List<Estudiante> datos)
    {
        Console.WriteLine("{0,-30} {1,12}", "ESTUDIANTE", "CALIFICACION");
        foreach (Estudiante e in datos)
            Console.WriteLine("{0,-30} {1,12:F2}", e.Nombre, e.Calificacion);
    }

    static double Promedio(List<Estudiante> datos)
    {
        double suma = 0;
        foreach (Estudiante e in datos) suma += e.Calificacion;
        return suma / datos.Count;
    }

    static int LeerEntero(string mensaje, int minimo, int maximo)
    {
        int valor;
        Console.Write(mensaje);
        while (!int.TryParse(Console.ReadLine(), out valor) || valor < minimo || valor > maximo)
            Console.Write($"Entrada invalida. Ingrese un entero entre {minimo} y {maximo}: ");
        return valor;
    }

    static double LeerDouble(string mensaje, double minimo, double maximo)
    {
        double valor;
        Console.Write(mensaje);
        while (!double.TryParse(Console.ReadLine(), out valor) || double.IsNaN(valor) ||
               double.IsInfinity(valor) || valor < minimo || valor > maximo)
            Console.Write($"Entrada invalida. Ingrese un numero entre {minimo} y {maximo}: ");
        return valor;
    }
}
