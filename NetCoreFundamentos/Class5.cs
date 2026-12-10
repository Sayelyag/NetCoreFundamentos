using System;
using System.Collections.Generic;

namespace NetCoreFundamentos
{
    internal class Class05Colecciones
    {
        public static void GenararColeccionNumeros()
        {
            Console.Write("¿Cuántos números aleatorios quieres generar? ");
            if (!int.TryParse(Console.ReadLine(), out int cantidad) || cantidad <= 0)
            {
                Console.WriteLine("La cantidad debe ser un número entero mayor que cero.");
                return;
            }

            List<int> numeros = new List<int>();
            Random random = new Random();

            for (int i = 0; i < cantidad; i++)
            {
                numeros.Add(random.Next(1, 101));
            }

            Console.WriteLine("Números generados: " + string.Join(", ", numeros));
            Console.WriteLine("Suma: " + numeros.Sum());
            Console.WriteLine("Máximo: " + numeros.Max());
            Console.WriteLine("Mínimo: " + numeros.Min());
        }
    }
}
