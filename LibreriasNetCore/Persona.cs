using System;
using System.Collections.Generic;
using System.Text;

namespace LibreriasNetCore

{
    public enum TipoGenero
    {
        Hombre = 0,
        Mujer = 1,
        Otro = 2
    }


    public enum Paises { España, Brasil, EEUU }

    public class Persona {
        public Persona(string nombre, string apellidos) {
            //this.Nombre = nombre;
            //this.Apellidos = apellidos;
            //this.Domicilio = new Direccion();
            //this.Domicilio.Calle = "NO";
            //this.Domicilio.Ciudad = "Madrid";
            //this.Domicilio.CodigoPostal = 28903;
            this._DescripcionThis = "Valor por defecto";
        }

        public string _DescripcionThis;

        public string this[int index] {
            get {
                return this._DescripcionThis;
            }
            set
            {
                Random random = new Random();
                int dato = random.Next(1, 500);
                this._DescripcionThis = "Descripcion " + dato;
            }
        }

        public Direccion Domicilio { get; set; }

        public Direccion DomicilioVacaciones { get; set; }


        #region Propiedades

        public string Nombre { get; set; }

        public string Apellidos { get; set; }

        private int _Edad;

        public int Edad
        {

            get
            {

                return _Edad;

            }

            set
            {

                if (value < 0)
                {

                    throw new Exception("La edad no puede ser negativa");

                }
                else
                {

                    this._Edad = value;

                }

            }

        }


        private TipoGenero _Genero;

        public TipoGenero Genero
        {

            get
            {

                return _Genero;

            }

            set
            {

                if (value != TipoGenero.Hombre && value != TipoGenero.Mujer && value != TipoGenero.Otro)

                {

                    throw new Exception("El género no es válido");

                }

                else
                {

                    this._Genero = value;

                }

            }

        }

        public Paises Pais { get; set; }

        #endregion#region Metodos

        public string Saludar()

        {

            return "Hola soy " + this.Nombre;

        }

        #endregion

    }

}