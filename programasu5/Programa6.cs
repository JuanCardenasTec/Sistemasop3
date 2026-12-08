using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== PROGRAMA 6: ORGANIZACION DE MATRICULAS CON SHELLSORT ===");
        bool repetir;
        do
        {
            int cantidad = LeerEntero("\nCantidad de matriculas (minimo 15): ", 15, 10000);
            int[] matriculas = new int[cantidad];

            for (int i = 0; i < cantidad; i++)
                matriculas[i] = LeerEntero($"Matricula numerica {i + 1} (0 o mayor): ", 0, int.MaxValue);

            Console.WriteLine("\nMatriculas capturadas:");
            Mostrar(matriculas);
            ShellSort(matriculas);
            Console.WriteLine("\nMatriculas ordenadas ascendentemente:");
            Mostrar(matriculas);

            Console.Write("\nDesea ordenar otra secuencia? (S/N): ");
            string respuesta = (Console.ReadLine() ?? "").Trim();
            repetir = respuesta.Equals("S", StringComparison.OrdinalIgnoreCase);
        } while (repetir);

        Console.WriteLine("\nProceso terminado. Presione una tecla para salir.");
        Console.ReadKey();
    }

    // Ordenamiento Shell sobre enteros; no utiliza funciones predefinidas de ordenamiento.
    static void ShellSort(int[] arreglo)
    {
        for (int gap = arreglo.Length / 2; gap > 0; gap /= 2)
        {
            for (int i = gap; i < arreglo.Length; i++)
            {
                int temporal = arreglo[i];
                int j = i;

                while (j >= gap && arreglo[j - gap] > temporal)
                {
                    arreglo[j] = arreglo[j - gap];
                    j -= gap;
                }
                arreglo[j] = temporal;
            }
        }
    }

    static void Mostrar(int[] datos) => Console.WriteLine(string.Join(", ", datos));

    static int LeerEntero(string mensaje, int minimo, int maximo)
    {
        int valor;
        Console.Write(mensaje);
        while (!int.TryParse(Console.ReadLine(), out valor) || valor < minimo || valor > maximo)
            Console.Write($"Ingrese un entero entre {minimo} y {maximo}: ");
        return valor;
    }
}
