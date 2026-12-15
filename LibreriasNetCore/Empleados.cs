using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace LibreriasNetCore
{
    public class Empleados : Persona
    {
        protected int SalarioMinimo { get; set; }
        protected int DiasVacaciones { get; set; }
        public Empleados()
            {
            Debug.WriteLine("Constructor de la clase Empleados");
            this.SalarioMinimo = 1000;
        }

        public int GetSalarioMinimo()
        {
            return this.SalarioMinimo;
        }
        public int GetDiasVacaciones()
        {
           Debug.WriteLine("Metodo GetDiasVacaciones de la clase Empleados");
            return 22;
        }
    }
}
