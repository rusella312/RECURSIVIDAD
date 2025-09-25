using System;

namespace PracticaRecursividad
{
    // Clase principal que muestra el menú y gestiona la interacción con el usuario
    class Menu
    {
        public void Mostrar()
        {
            int opcion;
            do
            {
                Console.WriteLine("\n--- MENÚ PRINCIPAL ---");
                Console.WriteLine("1. Factorial");
                Console.WriteLine("2. Serie de Fibonacci");
                Console.WriteLine("3. Máximo Común Divisor (MCD)");
                Console.WriteLine("4. Cambio de monedas");
                Console.WriteLine("5. Torres de Hanoi");
                Console.WriteLine("6. Suma recursiva de dos números");
                Console.WriteLine("7. Contar dígitos de un número");
                Console.WriteLine("8. Salir");
                Console.Write("Seleccione una opción: ");
                if (!int.TryParse(Console.ReadLine(), out opcion)) opcion = 0;

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese un número para calcular su factorial: ");
                        int nF = int.Parse(Console.ReadLine());
                        Console.WriteLine($"Factorial de {nF} es {Factorial.Calcular(nF)}");
                        break;
                    case 2:
                        Console.Write("Ingrese la posición n de Fibonacci: ");
                        int nFib = int.Parse(Console.ReadLine());
                        Console.WriteLine($"Fibonacci({nFib}) = {Fibonacci.Calcular(nFib)}");
                        break;
                    case 3:
                        Console.Write("Ingrese el primer número: ");
                        int a = int.Parse(Console.ReadLine());
                        Console.Write("Ingrese el segundo número: ");
                        int b = int.Parse(Console.ReadLine());
                        Console.WriteLine($"MCD({a}, {b}) = {MCD.Calcular(a, b)}");
                        break;
                    case 4:
                        Console.Write("Ingrese el precio: ");
                        decimal precio = decimal.Parse(Console.ReadLine());
                        Console.Write("Ingrese el pago: ");
                        decimal paga = decimal.Parse(Console.ReadLine());
                        Monedas.CalcularCambio(precio, paga);
                        break;
                    case 5:
                        Console.Write("Ingrese el número de discos: ");
                        int discos = int.Parse(Console.ReadLine());
                        TorresHanoi.Mover(discos, 'A', 'C', 'B');
                        break;
                    case 6:
                        Console.Write("Ingrese el primer número: ");
                        int s1 = int.Parse(Console.ReadLine());
                        Console.Write("Ingrese el segundo número: ");
                        int s2 = int.Parse(Console.ReadLine());
                        Console.WriteLine($"Suma recursiva de {s1} + {s2} = {SumaRecursiva.Calcular(s1, s2)}");
                        break;
                    case 7:
                        Console.Write("Ingrese un número para contar sus dígitos: ");
                        int num = int.Parse(Console.ReadLine());
                        Console.WriteLine($"El número {num} tiene {ContarDigitos.Calcular(num)} dígito(s)");
                        break;
                    case 8:
                        Console.WriteLine("Saliendo...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        break;
                }
            } while (opcion != 8);
        }

        // El método Main se encuentra en Program.cs
    }
}
