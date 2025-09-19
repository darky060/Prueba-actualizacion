using System;

namespace Proyecto2
{
    public class Calculadora
    {
        public int Suma(int num1, int num2)
        {
            return num1 + num2;
        }

        public int Resta(int num1, int num2)
        {
            return num1 - num2;
        }

        public int Multiplicacion(int num1, int num2)
        {
            return num1 * num2;
        }

        public double Division(int num1, int num2)
        {
            if (num2 == 0)
            {
                Console.WriteLine("Error: No se puede dividir entre cero.");
                return double.NaN;
            }
            return (double)num1 / num2;
        }
    }
}