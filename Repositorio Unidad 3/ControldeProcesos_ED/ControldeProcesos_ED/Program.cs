using System;

class ColaCircular
{
    private int[] elementos;
    private int frente;
    private int final;
    private int cantidad;

    public ColaCircular(int capacidad)
    {
        elementos = new int[capacidad];
        frente = 0;
        final = -1;
        cantidad = 0;
    }

    public bool EstaVacia()
    {
        return cantidad == 0;
    }

    public bool EstaLlena()
    {
        return cantidad == elementos.Length;
    }

    public void Insertar(int proceso)
    {
        if (EstaLlena())
        {
            Console.WriteLine("La cola esta llena.");
            return;
        }

        final = (final + 1) % elementos.Length;
        elementos[final] = proceso;
        cantidad++;

        Console.WriteLine("Proceso insertado correctamente.");
    }

    public void Retirar()
    {
        if (EstaVacia())
        {
            Console.WriteLine("La cola esta vacia.");
            return;
        }

        Console.WriteLine("Proceso retirado: " + elementos[frente]);

        frente = (frente + 1) % elementos.Length;
        cantidad--;
    }

    public void Mostrar()
    {
        if (EstaVacia())
        {
            Console.WriteLine("No hay procesos pendientes.");
            return;
        }

        Console.WriteLine("Procesos pendientes:");

        for (int i = 0; i < cantidad; i++)
        {
            int posicion = (frente + i) % elementos.Length;
            Console.WriteLine(elementos[posicion]);
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        ColaCircular cola = new ColaCircular(5);
        int opcion;
        int proceso;

        do
        {
            Console.WriteLine("\n--- CONTROL DE PROCESOS ---");
            Console.WriteLine("1. Insertar proceso");
            Console.WriteLine("2. Retirar proceso");
            Console.WriteLine("3. Mostrar procesos");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opcion: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Ingrese una opcion valida.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese el numero del proceso: ");

                    if (int.TryParse(Console.ReadLine(), out proceso))
                    {
                        cola.Insertar(proceso);
                    }
                    else
                    {
                        Console.WriteLine("Numero de proceso invalido.");
                    }
                    break;

                case 2:
                    cola.Retirar();
                    break;

                case 3:
                    cola.Mostrar();
                    break;

                case 4:
                    Console.WriteLine("Programa finalizado.");
                    break;

                default:
                    Console.WriteLine("Opcion no valida.");
                    break;
            }

        } while (opcion != 4);
    }
}