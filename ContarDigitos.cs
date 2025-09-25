using System;

namespace PracticaRecursividad
{
    // Clase para contar los dígitos de un número de forma recursiva
    public static class ContarDigitos
    {
        /// <summary>
        /// Cuenta la cantidad de dígitos de un número entero de forma recursiva.
        /// </summary>
        public static int Calcular(int n)
        {
            n = Math.Abs(n);
            if (n < 10) return 1;
            return 1 + Calcular(n / 10);
        }
    }
}
