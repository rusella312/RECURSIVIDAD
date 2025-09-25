using System;

namespace PracticaRecursividad
{
    // Clase para resolver el problema de las Torres de Hanoi de forma recursiva
    public static class TorresHanoi
    {
        /// <summary>
        /// Muestra los pasos para mover n discos de un poste a otro.
        /// </summary>
        public static void Mover(int n, char origen, char destino, char auxiliar)
        {
            if (n <= 0)
            {
                Console.WriteLine("El número de discos debe ser mayor a cero.");
                return;
            }
            MoverRecursivo(n, origen, destino, auxiliar);
        }

        private static void MoverRecursivo(int n, char origen, char destino, char auxiliar)
        {
            if (n == 1)
            {
                Console.WriteLine($"Mover disco de {origen} a {destino}");
            }
            else
            {
                MoverRecursivo(n - 1, origen, auxiliar, destino);
                Console.WriteLine($"Mover disco de {origen} a {destino}");
                MoverRecursivo(n - 1, auxiliar, destino, origen);
            }
        }
    }
}
