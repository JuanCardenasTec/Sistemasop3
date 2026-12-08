using System;
using System.Collections.Generic;

class Producto
{
    public string Nombre { get; set; } = "";
    public decimal Precio { get; set; }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== PROGRAMA 2: INVENTARIO ORDENADO POR PRECIO (BURBUJA) ===");
        const int minimoProductos = 10;
        int cantidad = LeerEntero($"Cantidad de productos (minimo {minimoProductos}): ", minimoProductos, 500);
        List<Producto> inventario = new List<Producto>();

        for (int i = 0; i < cantidad; i++)
        {
            Console.Write($"\nNombre del producto {i + 1}: ");
            string nombre = Console.ReadLine() ?? "";
            while (string.IsNullOrWhiteSpace(nombre))
            {
                Console.Write("El nombre es obligatorio: ");
                nombre = Console.ReadLine() ?? "";
            }
            decimal precio = LeerDecimal("Precio: ", 0, 1000000000m);
            inventario.Add(new Producto { Nombre = nombre.Trim(), Precio = precio });
        }

        Console.WriteLine("\nInventario original:");
        Mostrar(inventario);
        BurbujaPorPrecio(inventario);
        Console.WriteLine("\nInventario ordenado de menor a mayor precio:");
        Mostrar(inventario);

        Console.WriteLine("\nProducto mas barato:");
        MostrarProducto(inventario[0]);
        Console.WriteLine("\nProducto mas caro:");
        MostrarProducto(inventario[inventario.Count - 1]);

        Console.WriteLine("\nPresione una tecla para salir.");
        Console.ReadKey();
    }

    // Se mueve el objeto completo, no solamente el precio.
    static void BurbujaPorPrecio(List<Producto> productos)
    {
        for (int i = 0; i < productos.Count - 1; i++)
        {
            bool huboCambio = false;
            for (int j = 0; j < productos.Count - 1 - i; j++)
            {
                if (productos[j].Precio > productos[j + 1].Precio)
                {
                    Producto temporal = productos[j];
                    productos[j] = productos[j + 1];
                    productos[j + 1] = temporal;
                    huboCambio = true;
                }
            }
            if (!huboCambio) break;
        }
    }

    static void Mostrar(List<Producto> productos)
    {
        Console.WriteLine("{0,-30} {1,15}", "PRODUCTO", "PRECIO");
        foreach (Producto p in productos)
            Console.WriteLine("{0,-30} {1,15:C2}", p.Nombre, p.Precio);
    }

    static void MostrarProducto(Producto p) =>
        Console.WriteLine($"{p.Nombre} - {p.Precio:C2}");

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
            Console.Write($"Ingrese un precio valido entre {minimo} y {maximo}: ");
        return valor;
    }
}
