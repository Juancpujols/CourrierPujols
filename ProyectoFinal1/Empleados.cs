using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinal1
{
    public class Empleados
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Direccion { get; set; }
        public string Cedula { get; set; }
        public string Telefono { get; set; }
        public string Tipo { get; set; }
        public int Edad { get; set; }
        public string Correo { get; set; }
        public string Clave { get; set; }
        public string Sucursal {get; set;}

        public Empleados(string nombre, string apellido, string direccion, string cedula, string telefono, string tipo, int edad, string correo, string clave, string sucursal)
        {
            Nombre = nombre;
            Apellido = apellido;
            Direccion = direccion;
            Cedula = cedula;
            Telefono = telefono;
            Tipo = tipo;
            Edad = edad;
            Correo = correo;
            Clave = clave;
            Sucursal = sucursal;
        }


    }
}
