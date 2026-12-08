using System;
using System.Collections.Generic;

class Venta
{
    public int Folio { get; set; }
    public decimal Cantidad { get; set; }
    public string Descripcion { get; set; } = "";
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== PROGRAMA 8: ORDENAMIENTO DE VENTAS POR FOLIO CON RADIX SORT ===");
        int cantidad = LeerEntero("Cantidad de ventas: ", 1, 100000);
        List<Venta> ventas = new List<Venta>();

        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine($"\nVenta {i + 1}");
            int folio = LeerEntero("Folio numerico (0 o mayor): ", 0, int.MaxValue);
            decimal importe = LeerDecimal("Cantidad/importe de la venta: ", 0, 1000000000000m);
            Console.Write("Descripcion: ");
            string descripcion = Console.ReadLine() ?? "";
            while (string.IsNullOrWhiteSpace(descripcion))
            {
                Console.Write("La descripcion es obligatoria: ");
                descripcion = Console.ReadLine() ?? "";
            }
            ventas.Add(new Venta { Folio = folio, Cantidad = importe, Descripcion = descripcion.Trim() });
        }

        Console.WriteLine("\nRegistros originales:");
        Mostrar(ventas);
        RadixSortVentas(ventas);
        Console.WriteLine("\nRegistros ordenados por folio:");
        Mostrar(ventas);
        Console.WriteLine("\nPresione una tecla para salir.");
        Console.ReadKey();
    }

    // Radix Sort estable aplicado a registros: se distribuyen objetos completos
    // usando el digito del folio, por lo que importe y descripcion no se separan.
    static void RadixSortVentas(List<Venta> ventas)
    {
        if (ventas.Count == 0) return;

        int maximo = ventas[0].Folio;
        foreach (Venta venta in ventas)
            if (venta.Folio > maximo) maximo = venta.Folio;

        Venta[] auxiliar = new Venta[ventas.Count];

        // Procesamiento por unidades, decenas, centenas y siguientes posiciones.
        for (long exp = 1; maximo / exp > 0; exp *= 10)
        {
            int[] conteo = new int[10];

            for (int i = 0; i < ventas.Count; i++)
            {
                int digito = (int)((ventas[i].Folio / exp) % 10);
                conteo[digito]++;
            }

            for (int i = 1; i < 10; i++)
                conteo[i] += conteo[i - 1];

            // Recorrer de derecha a izquierda conserva el orden relativo de folios iguales.
            for (int i = ventas.Count - 1; i >= 0; i--)
            {
                int digito = (int)((ventas[i].Folio / exp) % 10);
                auxiliar[--conteo[digito]] = ventas[i];
            }

            for (int i = 0; i < ventas.Count; i++)
                ventas[i] = auxiliar[i];

            if (exp > int.MaxValue / 10L) break;
        }
    }

    static void Mostrar(List<Venta> ventas)
    {
        Console.WriteLine("{0,-12} {1,16}  {2}", "FOLIO", "IMPORTE", "DESCRIPCION");
        foreach (Venta v in ventas)
            Console.WriteLine("{0,-12} {1,16:C2}  {2}", v.Folio, v.Cantidad, v.Descripcion);
    }

    static int LeerEntero(string mensaje, int minimo, int maximo)
    {
        int valor;
        Console.Write(mensaje);
        while (!int.TryParse(Console.ReadLine(), out valor) || valor < minimo || valor > maximo)
            Console.Write($"Ingrese un entero entre {minimo} y {maximo}: ");
        return valor;
    }

    static decimal LeerDecimal(string mensaje, decimal minimo, decimal maximo)
    {
        decimal valor;
        Console.Write(mensaje);
        while (!decimal.TryParse(Console.ReadLine(), out valor) || valor < minimo || valor > maximo)
            Console.Write($"Ingrese un importe valido entre {minimo} y {maximo}: ");
        return valor;
    }
}
