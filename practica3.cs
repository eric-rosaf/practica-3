
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Colegio Dios es Bueno ===");
        Console.WriteLine("Sistema de Calificaciones\n");

        // Cantidad de estudiantes
        Console.Write("¿Cuántos estudiantes deseas registrar?: ");
        int cantidad = int.Parse(Console.ReadLine());

        // Arreglos
        string[] nombres = new string[cantidad];
        string[] apellidos = new string[cantidad];
        double[] promedios = new double[cantidad];
        string[] literales = new string[cantidad];

        // Contadores
        int totalA = 0;
        int totalB = 0;
        int totalC = 0;
        int reprobados = 0;

        // Entrada de datos
        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine($"\n--- Estudiante #{i + 1} ---");

            Console.Write("Nombre: ");
            nombres[i] = Console.ReadLine();

            Console.Write("Apellido: ");
            apellidos[i] = Console.ReadLine();

            Console.Write("Nota 1: ");
            double nota1 = double.Parse(Console.ReadLine());

            Console.Write("Nota 2: ");
            double nota2 = double.Parse(Console.ReadLine());

            Console.Write("Nota 3: ");
            double nota3 = double.Parse(Console.ReadLine());

            Console.Write("Nota 4: ");
            double nota4 = double.Parse(Console.ReadLine());

            // Calcular promedio
            double promedio = (nota1 + nota2 + nota3 + nota4) / 4;
            promedios[i] = promedio;

            // Literal
            if (promedio >= 90)
            {
                literales[i] = "A";
                totalA++;
            }
            else if (promedio >= 80)
            {
                literales[i] = "B";
                totalB++;
            }
            else if (promedio >= 70)
            {
                literales[i] = "C";
                totalC++;
            }
            else
            {
                literales[i] = "Reprobado";
                reprobados++;
            }
        }

        // Ordenar por apellido
        for (int i = 0; i < cantidad - 1; i++)
        {
            for (int j = i + 1; j < cantidad; j++)
            {
                if (string.Compare(apellidos[i], apellidos[j]) > 0)
                {
                    // Intercambiar apellidos
                    string tempApellido = apellidos[i];
                    apellidos[i] = apellidos[j];
                    apellidos[j] = tempApellido;

                    // Intercambiar nombres
                    string tempNombre = nombres[i];
                    nombres[i] = nombres[j];
                    nombres[j] = tempNombre;

                    // Intercambiar promedios
                    double tempPromedio = promedios[i];
                    promedios[i] = promedios[j];
                    promedios[j] = tempPromedio;

                    // Intercambiar literales
                    string tempLiteral = literales[i];
                    literales[i] = literales[j];
                    literales[j] = tempLiteral;
                }
            }
        }

        // Mostrar listado
        Console.WriteLine("\n==============================================================");
        Console.WriteLine("Nombre     Apellido     Promedio     Literal");
        Console.WriteLine("==============================================================");

        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine($"{nombres[i],-10} {apellidos[i],-12} {promedios[i],-12:F2} {literales[i]}");
        }

        Console.WriteLine("==============================================================");

        // Mostrar totales
        Console.WriteLine("\nTotales:");
        Console.WriteLine($"Estudiantes en A: {totalA}");
        Console.WriteLine($"Estudiantes en B: {totalB}");
        Console.WriteLine($"Estudiantes en C: {totalC}");
        Console.WriteLine($"Estudiantes Reprobados: {reprobados}");

        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}

