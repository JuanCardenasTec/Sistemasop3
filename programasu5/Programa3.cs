using System;

class Program
{
    static long comparaciones = 0;
    static long llamadasRecursivas = 0;

    static void Main()
    {
        Console.WriteLine("=== PROGRAMA 3: CLASIFICACION DE 20 NUMEROS CON QUICKSORT ===");
        int[] numeros = new int[20];
        Console.WriteLine("1. Capturar numeros\n2. Generar numeros aleatorios");
        int opcion = LeerEntero("Seleccione una opcion: ", 1, 2);

        if (opcion == 1)
        {
            for (int i = 0; i < numeros.Length; i++)
                numeros[i] = LeerEntero($"Numero entero {i + 1}: ", int.MinValue, int.MaxValue);
        }
        else
        {
            Random aleatorio = new Random();
            for (int i = 0; i < numeros.Length; i++)
                numeros[i] = aleatorio.Next(-1000, 1001);
        }

        Console.WriteLine("\nAntes del ordenamiento:");
        Mostrar(numeros);
        QuickSort(numeros, 0, numeros.Length - 1);
        Console.WriteLine("\nDespues del ordenamiento (ascendente):");
        Mostrar(numeros);
        Console.WriteLine($"\nComparaciones de elementos: {comparaciones}");
        Console.WriteLine($"Llamadas recursivas a QuickSort: {llamadasRecursivas}");
        Console.WriteLine("\nPresione una tecla para salir.");
        Console.ReadKey();
    }

    static void QuickSort(int[] arreglo, int bajo, int alto)
    {
        llamadasRecursivas++;
        if (bajo < alto)
        {
            int indicePivote = Particionar(arreglo, bajo, alto);
            QuickSort(arreglo, bajo, indicePivote - 1);
            QuickSort(arreglo, indicePivote + 1, alto);
        }
    }

    // Coloca los menores o iguales al pivote a su izquierda.
    static int Particionar(int[] arreglo, int bajo, int alto)
    {
        int pivote = arreglo[alto];
        int i = bajo - 1;
        for (int j = bajo; j < alto; j++)
        {
            comparaciones++;
            if (arreglo[j] <= pivote)
            {
                i++;
                Intercambiar(arreglo, i, j);
            }
        }
        Intercambiar(arreglo, i + 1, alto);
        return i + 1;
    }

    static void Intercambiar(int[] arreglo, int a, int b)
    {
        if (a == b) return;
        int temporal = arreglo[a];
        arreglo[a] = arreglo[b];
        arreglo[b] = temporal;
    }

    static void Mostrar(int[] arreglo) => Console.WriteLine(string.Join(", ", arreglo));

    static int LeerEntero(string mensaje, int minimo, int maximo)
    {
        int valor;
        Console.Write(mensaje);
        while (!int.TryParse(Console.ReadLine(), out valor) || valor < minimo || valor > maximo)
            Console.Write($"Ingrese un entero entre {minimo} y {maximo}: ");
        return valor;
    }
}

