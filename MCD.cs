using System;

namespace PracticaRecursividad
{
    // Clase para calcular el Máximo Común Divisor (MCD) de forma recursiva
    public static class MCD
    {
        /// <summary>
        /// Calcula el MCD de dos números usando el algoritmo de Euclides recursivo.
        /// </summary>
        public static int Calcular(int a, int b)
        {
            if (b == 0) return Math.Abs(a);
            return Calcular(b, a % b);
        }
    }
}
