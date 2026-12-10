using System;
using System.Collections.Generic;
using System.Text;

namespace NetCoreFundamentos
{
    internal class Class02DiaSemana
    {
        public static string GetDiaSemana(int dia, int mes, int anyo)
        {
            int[] tablaDias = { 0, 3, 2, 5, 0, 3, 5, 1, 4, 6, 2, 4 };
            if (mes < 3)
            {
                anyo -= 1;
            }
            int diaSemana = (anyo + anyo / 4 - anyo / 100 + anyo / 400 + tablaDias[mes - 1] + dia) % 7;
            string[] diasSemana = { "Domingo", "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado" };
            return diasSemana[diaSemana];
        }
    }
}

