using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace LibreriasNetCore
{
    public class Empleados : Persona
    {
        public Empleados()
            {
            Debug.WriteLine("Constructor de la clase Empleados");
            this.salarioMinimo = 1000;
        }
    }
}
