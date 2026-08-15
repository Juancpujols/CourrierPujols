using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinal1
{
    public class Operador : Empleados
    {
        public Operador(string nombre, string apellido, string direccion, string cedula, string telefono, string tipo, int edad, string correo, string clave, string sucursal)
            : base(nombre, apellido, direccion, cedula, telefono, tipo, edad, correo, clave, sucursal)
        {
        }
        public string RegistrarPaquete(Paquete paquete)
        {
            return $"El operador {Nombre} registró el paquete #{paquete._PaqueteId}.";
        }
        public string AutorizarReclamacion(Reclamaciones reclamo)
        {
            reclamo._Estado = "Autorizada";
            return $"Operador {Nombre} cambió el estado de la reclamación #{reclamo._reclamacionID} a {reclamo._Estado}.";
        }
    }
}