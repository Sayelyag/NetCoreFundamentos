using System;
using System.Collections.Generic;
using System.Text;

namespace NetCoreFundamentos
{
    internal class Class03NetCore
    {
        public static void ExecClaseDateTime()
        {
            DateTime fecha = DateTime.Now;
            Console.WriteLine("Fecha actual: " + fecha);
            Console.WriteLine("Año: " + fecha.Year);
            Console.WriteLine("Mes: " + fecha.Month);
            Console.WriteLine("Dia: " + fecha.Day);
            //METODOS DE LA CLASE DATE TIME
            fecha = fecha.AddDays(31);
            Console.WriteLine("Fecha + 31 dias: " + fecha);
            Console.WriteLine("Feca larga: " + fecha.ToLongDateString());
            //METODOS STATICOS DE LA CLASE DATE TIME
            //10/12/2026
            //TENEMOS UN METODO LLAMADO IsLeapYear QUE DEVUELVE SI UN ANO ES BISIESTO O NO
            // fecha. IsLeapYear(2035);
            //UN METODO SE LLAMA SIEMPE DESDE LA CLASE, NO DESDE EL OBJETO
            Console.WriteLine("El año 2035 es bisiesto? " + DateTime.IsLeapYear(2035));
        }

        public static void ExecClassChar()
        {
            char letra = 'a';
            Console.WriteLine("Letra: " + letra);
            Console.WriteLine("Es letra? " + char.IsLetter(letra));
            Console.WriteLine("Es numero? " + char.IsNumber(letra));
            Console.WriteLine("Es simbolo? " + char.IsSymbol(letra));
            Console.WriteLine("Es mayuscula? " + char.IsUpper(letra));
            Console.WriteLine("Es minuscula? " + char.IsLower(letra));
        }

        public static void ExecClassString()
        {
            string texto = "Hola mundo";
            Console.WriteLine("Texto: " + texto);
            Console.WriteLine("Longitud: " + texto.Length);
            Console.WriteLine("Mayusculas: " + texto.ToUpper());
            Console.WriteLine("Minusculas: " + texto.ToLower());
            Console.WriteLine("Contiene 'mundo'? " + texto.Contains("mundo"));
            Console.WriteLine("Empieza con 'Hola'? " + texto.StartsWith("Hola"));
            Console.WriteLine("Termina con 'mundo'? " + texto.EndsWith("mundo"));
            Console.WriteLine("Reemplazar 'mundo' por 'C#': " + texto.Replace("mundo", "C#"));
        }
    }
}
