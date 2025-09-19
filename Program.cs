using System;
using Proyecto2;

namespace Proyecto2App
{
    class Program
    {
        static void Main(string[] args)
        {
            Calculadora calc = new Calculadora();
            bool continuar = true;

            while (continuar)
            {
                Console.WriteLine("\n--- CALCULADORA ---");
                Console.WriteLine("Ingrese el número 1:");
                int num1 = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Ingrese el número 2:");
                int num2 = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("\nSeleccione la operación:");
                Console.WriteLine("1. Suma");
                Console.WriteLine("2. Resta");
                Console.WriteLine("3. Multiplicación");
                Console.WriteLine("4. División");

                int opcion = Convert.ToInt32(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine($"Resultado: {calc.Suma(num1, num2)}");
                        break;
                    case 2:
                        Console.WriteLine($"Resultado: {calc.Resta(num1, num2)}");
                        break;
                    case 3:
                        Console.WriteLine($"Resultado: {calc.Multiplicacion(num1, num2)}");
                        break;
                    case 4:
                        Console.WriteLine($"Resultado: {calc.Division(num1, num2)}");
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

                Console.WriteLine("\n¿Desea realizar otra operación? (s/n)");
                string respuesta = Console.ReadLine().ToLower();
                continuar = (respuesta == "s");
            }

            Console.WriteLine("Gracias por usar la calculadora. ¡Hasta luego!");
        }
    }
}