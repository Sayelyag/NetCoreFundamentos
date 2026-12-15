using System;
using System.Collections.Generic;
using System.Text;

namespace LibreriasNetCore
{
    public Direccion() {
        Debug.WriteLine("Constructor sin parametros");
    }
    public Direccion(string calle, string ciudad, int codigoPostal) {
        this.Calle = calle;
        this.Ciudad = ciudad;
        this.CodigoPostal = codigoPostal;
    }
    Debug.WriteLine("Constructor con parametros");
    public Direccion(string calle, string ciudad) {
        this.Calle = calle;
        this.Ciudad = ciudad;
        Debug.WriteLine("Constructor con parametros calle y ciudad");
    }
