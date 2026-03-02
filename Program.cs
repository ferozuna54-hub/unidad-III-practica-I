using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int cantidadPersonas = PedirCantidadPersonas();

        List<string> nombres = new List<string>();
        List<int> edades = new List<int>();

        // Registro de personas
        for (int i = 0; i < cantidadPersonas; i++)
        {
            Console.Write($"\nNombre de la persona #{i + 1}: ");
            string nombre = Console.ReadLine();
            nombres.Add(nombre);

            while (true)
            {
                Console.Write("Edad: ");
                string entradaEdad = Console.ReadLine();

                try
                {
                    int edad = int.Parse(entradaEdad);
                    edades.Add(edad);
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Edad inválida. Intente nuevamente.");
                }
            }
        }

        MostrarResultados(nombres, edades);
    }

    // ===== FUNCIÓN 1 =====
    static int PedirCantidadPersonas()
    {
        int cantidad;

        while (true)
        {
            Console.Write("¿Cuántas personas desea registrar?: ");
            string entrada = Console.ReadLine();

            try
            {
                cantidad = int.Parse(entrada);

                if (cantidad < 1)
                    Console.WriteLine("Debe ingresar un número mayor o igual a 1.\n");
                else
                    return cantidad;
            }
            catch (FormatException)
            {
                Console.WriteLine("Entrada no válida. Debe ingresar un número entero.\n");
            }
        }
    }

    // ===== FUNCIÓN 2 =====
    static bool EsMayorDeEdad(int edad)
    {
        return edad >= 18;
    }

    // ===== PROCEDIMIENTO =====
    static void MostrarResultados(List<string> nombres, List<int> edades)
    {
        if (nombres.Count == 1)
        {
            Console.WriteLine("\nPersona registrada:");
            Console.WriteLine($"{nombres[0]} - {edades[0]} años");

            if (EsMayorDeEdad(edades[0]))
                Console.WriteLine("Es mayor de edad.");
            else
                Console.WriteLine("Es menor de edad.");
        }
        else
        {
            List<string> mayores = new List<string>();
            List<string> menores = new List<string>();

            Console.WriteLine("\nLista general de personas:");

            for (int i = 0; i < nombres.Count; i++)
            {
                Console.WriteLine($"{nombres[i]} - {edades[i]} años");

                if (EsMayorDeEdad(edades[i]))
                    mayores.Add($"{nombres[i]} - {edades[i]} años");
                else
                    menores.Add($"{nombres[i]} - {edades[i]} años");
            }

            if (mayores.Count > 0)
            {
                Console.WriteLine("\nMayores de edad:");
                foreach (string persona in mayores)
                    Console.WriteLine(persona);
            }

            if (menores.Count > 0)
            {
                Console.WriteLine("\nMenores de edad:");
                foreach (string persona in menores)
                    Console.WriteLine(persona);
            }
        }
    }
}