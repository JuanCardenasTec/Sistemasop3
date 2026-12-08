using System;

class Program
{
    static long comparaciones = 0;
    static long movimientos = 0;

    static void Main()
    {
        Console.WriteLine("=== PROGRAMA 5: ORDENAMIENTO DE TIEMPOS CON SHELLSORT ===");
        Console.WriteLine("1. Capturar tiempos\n2. Generar tiempos aleatorios");
        int opcion = LeerEntero("Seleccione una opcion: ", 1, 2);
        int cantidad = LeerEntero("Cantidad de mediciones: ", 1, 10000);
        double[] tiempos = new double[cantidad];

        if (opcion == 1)
        {
            for (int i = 0; i < cantidad; i++)
                tiempos[i] = LeerDouble($"Tiempo {i + 1} (segundos, 0 o mayor): ", 0, 1e12);
        }
        else
        {
            Random random = new Random();
            for (int i = 0; i < cantidad; i++)
                tiempos[i] = Math.Round(random.NextDouble() * 100, 3);
        }

        Console.WriteLine("\nTiempos originales:");
        Mostrar(tiempos);
        ShellSort(tiempos);
        Console.WriteLine("\nTiempos ordenados de menor a mayor:");
        Mostrar(tiempos);
        Console.WriteLine($"\nComparaciones: {comparaciones}");
        Console.WriteLine($"Movimientos (asignaciones al arreglo): {movimientos}");
        Console.WriteLine("\nPresione una tecla para salir.");
        Console.ReadKey();
    }

    // ShellSort usa intervalos gap que se reducen a la mitad hasta llegar a 1.
    static void ShellSort(double[] arreglo)
    {
        for (int gap = arreglo.Length / 2; gap > 0; gap /= 2)
        {
            for (int i = gap; i < arreglo.Length; i++)
            {
                double temporal = arreglo[i];
                int j = i;

                while (j >= gap)
                {
                    comparaciones++;
                    if (arreglo[j - gap] > temporal)
                    {
                        arreglo[j] = arreglo[j - gap];
                        movimientos++;
                        j -= gap;
                    }
                    else break;
                }

                arreglo[j] = temporal;
                movimientos++;
            }
        }
    }

    static void Mostrar(double[] datos)
    {
        foreach (double valor in datos)
            Console.Write(valor.ToString("F3") + "  ");
        Console.WriteLine();
    }

    static int LeerEntero(string mensaje, int minimo, int maximo)
    {
        int valor;
        Console.Write(mensaje);
        while (!int.TryParse(Console.ReadLine(), out valor) || valor < minimo || valor > maximo)
            Console.Write($"Ingrese un entero entre {minimo} y {maximo}: ");
        return valor;
    }

    static double LeerDouble(string mensaje, double minimo, double maximo)
    {
        double valor;
        Console.Write(mensaje);
        while (!double.TryParse(Console.ReadLine(), out valor) || double.IsNaN(valor) ||
               double.IsInfinity(valor) || valor < minimo || valor > maximo)
            Console.Write($"Ingrese un numero valido entre {minimo} y {maximo}: ");
        return valor;
    }
}
