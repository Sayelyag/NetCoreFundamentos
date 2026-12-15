using System;
using System.Collections.Generic;
using System.Text;

namespace LibreriasNetCore
{
    public class Director : Empleados
    {
        public Director()
        {
            this.salarioMinimo = 2000;
            Debug.WriteLine("Constructor de la clase Director");
        }
    }
}
