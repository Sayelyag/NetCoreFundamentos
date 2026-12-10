using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace NetCoreFundamentos
{
    internal class Class04ReverseString
    {
        public static string ReverseString(string input)
        {
            Stopwatch krono = new Stopwatch();
            StringBuilder sb = new StringBuilder(input);
            krono.Start();
            int longitud = input.Length;
            for (int i = 0; i < longitud; i++)
            {
                //recuepramos e l ultio caracter
                char letra = input[longitud - 1];
                //eliminamos el ultimo caracter
                input = input.Remove(longitud - 1, 1);
                //lo añadimos en la posicion i
                input = input.Insert(i, letra.ToString());
            }
            krono.Stop();
            Console.WriteLine("Tiempo de ejecucion: " + krono.ElapsedMilliseconds + " ms");
            return sb. ToString();
        }

        public static string ReverseStringBuilder(string input)
        {
            Stopwatch krono = new Stopwatch();
            StringBuilder sb = new StringBuilder(input);
            krono.Start();
            int longitud = input.Length;
            for (int i = 0; i < longitud; i++)
            {
                //recuepramos e l ultio caracter
                char letra = input[longitud - 1];
                //eliminamos el ultimo caracter
                input = input.Remove(longitud - 1, 1);
                //lo añadimos en la posicion i
                input = input.Insert(i, letra.ToString());
            }
            krono.Stop();
            Console.WriteLine("Tiempo de ejecucion: " + krono.ElapsedMilliseconds + " ms");
            return sb.ToString();
        }
    }
}
