using NetCoreFundamentos;
using TextCopy;
using LibreriasNetCore;

Console.WriteLine("Hello, Worldooooo!");
Empleados empleados = new Empleados();
empleados.Nombre = "EJEMPLO1";
empleados.Apellidos = "EJEMPLO2";
Director director = new Director();
director.Nombre = "EJEMPLO3";
director.Apellidos = "EJEMPLO4";
Console.WriteLine(empleados.GetNombreCompeto());
Console.WriteLine("Salario empleado: " + empleados.SalarioMinimo);
Console.WriteLine("Dias vacaciones empleado: " + empleados.DiasVacaciones);
Console.WriteLine("================================");
Console.WriteLine(director.GetNombreCompleto());
Console.WriteLine("Salario director: " + director.SalarioMinimo);
Console.WriteLine("Dias vacaciones empleado: " + director.DiasVacaciones);

List<Empleados> empleado = new List<Empleados>();
empleado.Add(new Empleados() { Nombre = "Empleado 1", Apellidos = "Apellido 1" });
empleado.Add(new Empleados() { Nombre = "Empleado 2", Apellidos = "Apellido 2" });
empleado.Add(new Empleados() { Nombre = "Empleado 3", Apellidos = "Apellido 3" });

foreach (Empleados emp in empleado)
{
    Console.WriteLine(emp.GetNombreCompleto());
}
//Persona persona = new Persona();
//persona[e] = "Valor 1";
//persona[1] = "Valor 2";
//persona.Nombre = "Alumno";
//persona.Apellidos = "Net Core";
//persona.Edad = 26;
//persona.Genero = TipoGenero.Mujer;
//persona.Nacionalidad = Paises.Francia;
//persona.Genero = (TipoGenero)1;
//Console.WriteLine(persona.GetNombreCompleto());

//Console.WriteLine("Nombre: " + persona.Nombre);
//Console.WriteLine("Apellidos: " + persona.Apellidos);
//Console.WriteLine("Edad: " + persona.Edad);
//Console.WriteLine("Género: " + persona.Genero);
//Console.WriteLine("Introduzca un texto: ");
////string texto = Console.ReadLine();
//string texto = ClipboardService.GetText();
//string resultado = Class04ReverseString.ReverseString(texto);
//Console.WriteLine(resultado);
//Console.WriteLine(resultado);
//string resultado = Class04ReverseString.ReverseStringBuilder(texto);
//Console.WriteLine(resultado);
//TENEMOS TIPOS DE DATOS Y TODO SON CLASES
//UNA CLASE ESTA COMPUESTA POR PROPIEDADES Y METODOS.
//TENEMOS POO
//TIPOS DE DATO
//Class03ClasesNetCore.ExecClaseDateTime();
//Class03ClasesNetCore.ExecClassChar();
//Class03ClasesNetCore.ExecClassString();
//Console.WriteLine("Inicio de programa");
//Console.WriteLine("Introduzca día: ");
//int dia = int.Parse(Console.ReadLine());
//Console.WriteLine("Introduzca mes: ");
//int mes = int.Parse(Console.ReadLine());
//Console.WriteLine("Introduzca año: ");
//int anyo = int.Parse(Console.ReadLine());
//string diaSemana = Class02DiaSemana.GetDiaSemana(dia, mes, anyo);
//Console.WriteLine("El día de la semana es: " + diaSemana);
//Class01Prueba.MensajePrueba();
//Console.WriteLine("Dame tu nombre: ")
//string nombre = Console.ReadLine();
////podemos llamar a nuestro método en la clase Class01Prueba y pasarle un parametro
//string respuesta = Class01Prueba.MensajeBienvenida(nombre);
//Console.WriteLine(respuesta);
//Console.WriteLine("Dame numero 1: ");
//int num1 = int.Parse(Console.ReadLine());
//Console.WriteLine("Dame número 2: ");
//int num2 = int.Parse(Console.ReadLine());
//int suma = Class01Prueba.SumarNumeros(num1, num2);
//Console.WriteLine("La suma de los números es: " + suma);



//int numero = 0;
//string texto = "Hola miercoles";
////las conversiones son obligatorias
////numero = Convert.ToInt32(texto); //esto nos va a dar error porque no se puede convertir un texto a numero
//texto = numero.ToString(); //esto si se puede convertir un numero a texto
//float numeroDecimal = 4.5f;
//numero = (int)numeroDecimal;
//if (numero >= 0)
//{
//    Console.WriteLine("Positivo");
//}else if (numero <= 0)
//{
//    Console.WriteLine("Negativo");
//}
//else { 
//    Console.WriteLine("Cero");
//}
//for (int i = 1; i <= 10; i++)
//{
//    Console.WriteLine("Valor de i: " + i);
//}
Console.WriteLine("Fin de programa");