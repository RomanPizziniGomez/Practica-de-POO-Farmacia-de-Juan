using System;
using System.Collections.Generic;

class Program
{
    // Diccionario para inventario: nombre → (cantidad, precio)
    static Dictionary<string, (int cantidad, double precio)> inventario = new Dictionary<string, (int, double)>();
    static double totalVentas = 0;

    static void Main()
    {
        int opcion;
        do
        {
            Console.WriteLine("Juan Farmacia");
            Console.WriteLine("1. Registrar medicamento");
            Console.WriteLine("2. Consultar inventario");
            Console.WriteLine("3. Vender medicamento");
            Console.WriteLine("4. Mostrar total de ventas");
            Console.WriteLine("5. Salir");
            Console.Write("Elige una opción: ");
            
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1: RegistrarMedicamento(); break;
                case 2: ConsultarInventario(); break;
                case 3: VenderMedicamento(); break;
                case 4: MostrarTotalVentas(); break;
                case 5: Console.WriteLine("Saliendo..."); break;
                default: Console.WriteLine("Opción inválida."); break;
            }

        } while (opcion != 5);
    }

    static void RegistrarMedicamento()
    {
        Console.Write("Nombre del medicamento: ");
        string nombre = Console.ReadLine();

        Console.Write("Cantidad disponible: ");
        int cantidad = int.Parse(Console.ReadLine());

        Console.Write("Precio por unidad: ");
        double precio = double.Parse(Console.ReadLine());

        inventario[nombre] = (cantidad, precio);
        Console.WriteLine("Medicamento registrado correctamente.");
    }

    static void ConsultarInventario()
    {
        Console.WriteLine("\n--- Inventario Actual ---");
        foreach (var item in inventario)
        {
            Console.WriteLine($"Nombre: {item.Key}, Cantidad: {item.Value.cantidad}, Precio: {item.Value.precio}");
        }
    }

    static void VenderMedicamento()
    {
        Console.Write("Nombre del medicamento a vender: ");
        string nombre = Console.ReadLine();

        if (inventario.ContainsKey(nombre))
        {
            Console.Write("Cantidad a vender: ");
            int cantidadVenta = int.Parse(Console.ReadLine());

            var (cantidad, precio) = inventario[nombre];

            if (cantidadVenta <= cantidad)
            {
                inventario[nombre] = (cantidad - cantidadVenta, precio);
                double venta = cantidadVenta * precio;
                totalVentas += venta;
                Console.WriteLine($"Venta realizada. Total: {venta}");
            }
            else
            {
                Console.WriteLine("No hay suficiente stock.");
            }
        }
        else
        {
            Console.WriteLine("El medicamento no existe en el inventario.");
        }
    }

    static void MostrarTotalVentas()
    {
        Console.WriteLine($"Total de ventas del día: {totalVentas}");
    }
}