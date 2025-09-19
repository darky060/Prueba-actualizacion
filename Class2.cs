using Proyecto2;

Calculadora calc = new Calculadora();
Console.WriteLine("Ingrese el numero 1:");
int num1 = Console.Readline();
int totalsuma = calc.Suma(5, 7);
Console.WriteLine("El total de la suma es: ", totalsuma);
Console.WriteLine("El total de la suma es: {totalsuma}");