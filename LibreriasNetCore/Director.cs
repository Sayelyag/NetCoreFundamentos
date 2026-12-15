using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace LibreriasNetCore
{
    public class Director : Empleados
    {
        protected int SalarioMinimo { get; set; }
        protected int DiasVacaciones { get; set; }
        public Director()
        {
            Debug.WriteLine("Constructor de la clase Empleados");
            this.SalarioMinimo = 2000;

        }

        public int GetSalarioMinimo()
        {
            return this.SalarioMinimo;
        }
        public new int GetDiasVacaciones()
        {
            int vacasempleado = base.GetDiasVacaciones();
            Debug.WriteLine("Vacaciones Director");
            return vacasempleado;
        }
    }
}
