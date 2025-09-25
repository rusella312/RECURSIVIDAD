using System;

namespace PracticaRecursividad
{
    // Clase para sumar dos números de forma recursiva (sin usar + directamente)
    public static class SumaRecursiva
    {
        /// <summary>
        /// Suma dos enteros de forma recursiva usando solo incremento/decremento.
        /// </summary>
        public static int Calcular(int a, int b)
        {
            if (b == 0) return a;
            if (b > 0) return Calcular(a + 1, b - 1);
            return Calcular(a - 1, b + 1);
        }
    }
}
