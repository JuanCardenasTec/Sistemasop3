using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== PROGRAMA 7: ORDENAMIENTO DE IDENTIFICACIONES CON RADIX SORT ===");
        int cantidad = LeerEntero("Cantidad de identificaciones: ", 1, 100000);
        int[] numeros = new int[cantidad];

        Console.WriteLine("1. Capturar numeros\n2. Generar numeros aleatorios");
        int opcion = LeerEntero("Seleccione una opcion: ", 1, 2);

        if (opcion == 1)
        {
            for (int i = 0; i < cantidad; i++)
                numeros[i] = LeerEntero($"Identificacion {i + 1} (no negativa): ", 0, int.MaxValue);
        }
        else
        {
            Random random = new Random();
            for (int i = 0; i < cantidad; i++)
                numeros[i] = random.Next(0, 1000000);
        }

        Console.WriteLine("\nNumeros originales:");
        Mostrar(numeros);
        RadixSort(numeros);
        Console.WriteLine("\nNumeros ordenados:");
        Mostrar(numeros);
        Console.WriteLine("\nPresione una tecla para salir.");
        Console.ReadKey();
    }

    static void RadixSort(int[] arreglo)
    {
        if (arreglo.Length == 0) return;

        int maximo = arreglo[0];
        foreach (int numero in arreglo)
            if (numero > maximo) maximo = numero;

        int[] auxiliar = new int[arreglo.Length];

        // Se procesa primero unidades, despues decenas, centenas, etc.
        // En cada digito se distribuyen los valores en 10 posiciones (0 a 9).
        for (long exp = 1; maximo / exp > 0; exp *= 10)
        {
            int[] conteo = new int[10];

            // Contar cuantas veces aparece cada digito en la posicion actual.
            for (int i = 0; i < arreglo.Length; i++)
            {
                int digito = (int)((arreglo[i] / exp) % 10);
                conteo[digito]++;
            }

            // Convertir el conteo en posiciones acumuladas.
            for (int i = 1; i < 10; i++)
                conteo[i] += conteo[i - 1];

            // Distribuir de derecha a izquierda para mantener estabilidad.
            for (int i = arreglo.Length - 1; i >= 0; i--)
            {
                int digito = (int)((arreglo[i] / exp) % 10);
                auxiliar[--conteo[digito]] = arreglo[i];
            }

            // Copiar la secuencia distribuida al arreglo original.
            Array.Copy(auxiliar, arreglo, arreglo.Length);

            // Evita desbordamiento de exp al terminar con enteros grandes.
            if (exp > int.MaxValue / 10L) break;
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
