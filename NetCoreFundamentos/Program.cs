using NetCoreFundamentos;
using System;
using LibreriasNetCore;
internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, Worldooooo!");
        Persona persona = new Persona();
        persona.Nombre = "Juan";
        persona.Apellidos = "Perez";
        persona.Edad = 30;
        persona.Genero = TipoGenero.Masculino;
        persona.Nacionalidad = Paises.España;
        Console.WriteLine("Nombre: " + persona.Nombre);
        Console.WriteLine("Apellidos: " + persona.Apellidos);
        Console.WriteLine("Edad: " + persona.Edad);
        Console.WriteLine("Genero: " + persona.Genero);
        Console.WriteLine("Nacionalidad: " + persona.Nacionalidad);
        //Console.WriteLine("Introduzca un texto: ");
        //string texto = Console.ReadLine();
        //string resultado = Class04ReverseString.ReverseString(texto);
        //Console.WriteLine(resultado);
        //string resultado = Class04ReverseString.ReverseStringBuilder(texto);
        //Console.WriteLine(resultado);


        Class05Colecciones.GenararColeccionNumeros();




        //TENEMOS TIPOS DE DATOS Y TODO SON CLASES
        //UNA CLASE ESTA COMPUESTA POR PROPIEDADES Y METODOS.
        //TENEMOS POO
        //TIPOS DE DATO
        //Class01Prueba.MensajePrueba();
        //Class02DiaSemana.GetDiaSemana(1, 1, 2024);
        //Class03NetCore.ExecClaseDateTime();
        //Class03NetCore.ExecClassChar();
        //Class03NetCore.ExecClassString();

        //Console.WriteLine("Introduce el dia: ");
        //int dia = int.Parse(Console.ReadLine() ?? string.Empty);
        //Console.WriteLine("Introduce el mes: ");
        //int mes = int.Parse(Console.ReadLine() ?? string.Empty);
        //Console.WriteLine("Introduce el año: ");
        //int anyo = int.Parse(Console.ReadLine() ?? string.Empty);

        //Console.WriteLine("El dia de la semana es: " + Class02DiaSemana.GetDiaSemana(dia, mes, anyo));
        //Console.WriteLine("Introduce tu nombre");
        //string nombre = Console.ReadLine() ?? string.Empty;

        //string respuesta = Class01Prueba.MensajeBienvenida(nombre);
        //Console.WriteLine(respuesta);

        //Console.WriteLine("Dame numero 1: ");
        //int num1 = int.Parse(Console.ReadLine() ?? string.Empty);
        //Console.WriteLine("Dame numero 2: ");
        //int num2 = int.Parse(Console.ReadLine() ?? string.Empty);
        //int suma = Class01Prueba.SumarNumeros(num1, num2);
        //Console.WriteLine("La suma de los numeros es: " + suma);

        //int numero = 0;
        //string texto = "Hola miercoles";


        //texto = numero.ToString();
        //float numeroDecimal = 4.5f;
        //numero = (int)numeroDecimal;
        //if (numero >= 0)
        //{
        //    Console.WriteLine("POSITIVO");
        //}
        //else if (numero <= 0)
        //{
        //    Console.WriteLine("NEGATIVO");
        //}
        //else
        //{
        //    Console.WriteLine("CERO");
        //}
        Console.WriteLine("Fin de programa");
    }
}