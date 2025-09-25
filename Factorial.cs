using System;

namespace PracticaRecursividad
{
    // Clase para calcular el factorial de un número de forma recursiva
    public static class Factorial
    {
        /// <summary>
        /// Calcula el factorial de n de forma recursiva.
        /// </summary>
        public static long Calcular(int n)
        {
            if (n < 0) throw new ArgumentException("El número debe ser no negativo.");
            if (n == 0 || n == 1) return 1;
            return n * Calcular(n - 1);
        }
    }
}
