using System;
using System.Collections.Generic;
using System.Text;

namespace LibreriasNetCore
{
    public class Mes
    {
        public string Nombre { get; set; }
        public int TemperaturaMaxima { get; set; }
        public int TemperaturaMinima { get; set; }


        public int GetTemperaturaMedia()
        {
            return (this.TemperaturaMaxima + this.TemperaturaMinima) / 2;
        }
    }
}
