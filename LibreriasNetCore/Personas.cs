using System;
using System.Collections.Generic;
using System.Text;

namespace LibreriasNetCore
{
    public enum TipoGenero
    {
        Masculino = 0,
        Femenino = 1,
        Otro = 2
    }
    public class Personas
    {
        private string _nombre;
        private string _apellidos;
        private int _edad;
        public string Nombre
        {
            get { return _nombre; }
            set { this._nombre = value; }
        }

        public string Apellidos
        {
            get { return _apellidos; }
            set { this._apellidos = value; }
        }

        public int Edad
        {
            get { return _edad; }
            set {
                if (value < 0){
                    //error silencioso, no hacemos nada
                    throw new Exception("La edad no puede ser negativa");
                }else {
                    this._edad = value;
                } 
            }
        }
    }
}
