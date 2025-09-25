using System;

namespace PracticaRecursividad
{
    // Clase para calcular el cambio mínimo en monedas
    public static class Monedas
    {
        /// <summary>
        /// Calcula y muestra el cambio mínimo usando denominaciones comunes.
        /// </summary>
        public static void CalcularCambio(decimal precio, decimal paga)
        {
            if (paga < precio)
            {
                Console.WriteLine("El pago es insuficiente.");
                return;
            }
            decimal[] denominaciones = { 100, 50, 20, 10, 5, 1, 0.5m, 0.2m, 0.01m };
            decimal cambio = paga - precio;
            Console.WriteLine($"Cambio a devolver: {cambio:C2}");
            foreach (var d in denominaciones)
            {
                int cantidad = (int)(cambio / d);
                if (cantidad > 0)
                {
                    Console.WriteLine($"{cantidad} x {d:C2}");
                    cambio -= cantidad * d;
                    cambio = Math.Round(cambio, 2); // Evitar errores de punto flotante
                }
            }
        }
    }
}
