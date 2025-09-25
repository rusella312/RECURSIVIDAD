using System;

namespace PracticaRecursividad
{
    // Clase para calcular el término n de la serie de Fibonacci de forma recursiva
    public static class Fibonacci
    {
        /// <summary>
        /// Calcula el n-ésimo término de Fibonacci de forma recursiva.
        /// </summary>
        public static long Calcular(int n)
        {
            if (n < 0) throw new ArgumentException("El número debe ser no negativo.");
            if (n == 0) return 0;
            if (n == 1) return 1;
            return Calcular(n - 1) + Calcular(n - 2);
        }
    }
}
