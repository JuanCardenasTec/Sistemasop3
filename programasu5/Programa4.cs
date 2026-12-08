using System;
using System.Collections.Generic;

class Participante
{
    public string Nombre { get; set; } = "";
    public int Puntuacion { get; set; }
}

class Program
{
    static long comparaciones = 0;
    static long intercambios = 0;

    static void Main()
    {
        Console.WriteLine("=== PROGRAMA 4: RANKING DEPORTIVO CON QUICKSORT ===");
        int cantidad = LeerEntero("Cantidad de participantes: ", 1, 500);
        List<Participante> participantes = new List<Participante>();

        for (int i = 0; i < cantidad; i++)
        {
            Console.Write($"\nNombre del participante {i + 1}: ");
            string nombre = Console.ReadLine() ?? "";
            while (string.IsNullOrWhiteSpace(nombre))
            {
                Console.Write("El nombre es obligatorio: ");
                nombre = Console.ReadLine() ?? "";
            }
            int puntos = LeerEntero("Puntuacion (0 o mayor): ", 0, int.MaxValue);
            participantes.Add(new Participante { Nombre = nombre.Trim(), Puntuacion = puntos });
        }

        Console.WriteLine("\nParticipantes registrados:");
        Mostrar(participantes);
        QuickSort(participantes, 0, participantes.Count - 1);

        Console.WriteLine("\n=== RANKING (MAYOR A MENOR) ===");
        for (int i = 0; i < participantes.Count; i++)
            Console.WriteLine($"{i + 1,3}. {participantes[i].Nombre,-30} {participantes[i].Puntuacion,8} puntos");

        Console.WriteLine($"\nComparaciones: {comparaciones}");
        Console.WriteLine($"Intercambios: {intercambios}");
        Console.WriteLine("\nPresione una tecla para salir.");
        Console.ReadKey();
    }

    // Quicksort descendente: el pivote queda entre puntuaciones mayores y menores.
    static void QuickSort(List<Participante> datos, int bajo, int alto)
    {
        if (bajo < alto)
        {
            int pivote = Particionar(datos, bajo, alto);
            QuickSort(datos, bajo, pivote - 1);
            QuickSort(datos, pivote + 1, alto);
        }
    }

    static int Particionar(List<Participante> datos, int bajo, int alto)
    {
        int pivote = datos[alto].Puntuacion;
        int i = bajo - 1;
        for (int j = bajo; j < alto; j++)
        {
            comparaciones++;
            if (datos[j].Puntuacion >= pivote)
            {
                i++;
                Intercambiar(datos, i, j);
            }
        }
        Intercambiar(datos, i + 1, alto);
        return i + 1;
    }

    static void Intercambiar(List<Participante> datos, int a, int b)
    {
        if (a == b) return;
        Participante temporal = datos[a];
        datos[a] = datos[b];
        datos[b] = temporal;
        intercambios++;
    }

    static void Mostrar(List<Participante> datos)
    {
        foreach (Participante p in datos)
            Console.WriteLine($"{p.Nombre} - {p.Puntuacion} puntos");
    }

    static int LeerEntero(string mensaje, int minimo, int maximo)
    {
        int valor;
        Console.Write(mensaje);
        while (!int.TryParse(Console.ReadLine(), out valor) || valor < minimo || valor > maximo)
            Console.Write($"Ingrese un entero entre {minimo} y {maximo}: ");
        return valor;
    }
}
