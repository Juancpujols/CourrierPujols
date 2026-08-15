using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinal1
{
    public class Mensajero : Empleados
    {
        public int _mensajeroID;
        public string _vehiculo;
        public Mensajero(int mensajeroID, string vehiculo, string nombre, string apellido, string direccion, string cedula, string telefono, string tipo, int edad, string correo, string clave, string sucursal)
            : base(nombre, apellido, direccion, cedula, telefono, tipo, edad, correo, clave, sucursal)
        {
            _mensajeroID = mensajeroID;
            _vehiculo = vehiculo;


        }
        public string EntregarPaquete(Paquete paquete)
        {
            paquete._estado = "Entregado";
            return $"El mensajero {Nombre} entregó el paquete #{paquete._PaqueteId}.";
        }

        public string DevolverPaquete(Paquete paquete)
        {
            paquete._estado = "Devuelto";
            return $"El mensajero {Nombre} devolvió el paquete #{paquete._PaqueteId}.";
        }
    }
}
