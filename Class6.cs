using System;
public static class Numbers
{
	//public bool EsPar(int numero)
	//{
	// bool par = (Numero % 2) == 0;
	// return par;
	//}

	//public bool EsPar(int Numero)
	//{
	// return (Numero % 2) == 0;
	//}

	public static bool EsPar(int Numero) => (Numero % 2) == 0;

	//Metodo para validar si es primo
	public static bool EsPrimo(int Numero)
    { 
        // Los números menores o iguales a 1 no son primos.
        if (numero <= 1) return false;

        // 2 es el único número primo par.
        if (numero == 2) return true;

        // Si es par y diferente de 2, no es primo.
        if (numero % 2 == 0) return false;

        // Solo es necesario verificar hasta la raíz cuadrada del número.
        for (int i = 3; i * i <= numero; i += 2)
        {
            if (numero % i == 0)
            {
                return false;
            }
        }
        return true;
    }

}
	//Metodo para calcular factortial
	
}
