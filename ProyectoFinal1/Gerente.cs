using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinal1
{
    public class Gerente : Empleados
    {
        public Gerente(string nombre, string apellido, string direccion, string cedula, string telefono, string tipo, int edad, string correo, string clave, string sucursal)
            : base(nombre, apellido, direccion, cedula, telefono, tipo, edad, correo, clave, sucursal)
        {
        }
        public string RegistrarMensajero(Mensajero mensajero)
        {
            return $"Gerente {Nombre} registró al mensajero {mensajero.Nombre}.";
        }

        public string AutorizarReclamacion(Reclamaciones reclamo)
        {
            reclamo.CambiarEstado("Autorizada");
            return $"Reclamación autorizada por el gerente {Nombre}.";
        }
    }

}
