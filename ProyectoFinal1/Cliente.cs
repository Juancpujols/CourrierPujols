using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinal1
{
    internal class Cliente
    {
        public int _clienteID;
        public string _nombre;
        public string _cedula;
        public int _edad;
        public string _direccion;   
        public string _correo;
        public string _telefono;
        public string _clave;

        public Cliente(int clienteID, int edad, string nombre, string cedula, string direccion, string correo, string telefono, string clave)
        {
            _clienteID = clienteID;
            _edad = edad;
            _nombre = nombre;
            _cedula = cedula;
            _direccion = direccion;
            _correo = correo;
            _telefono = telefono;
            _clave = clave;
        }
        public string MostrarCliente()
        {
            return $"Cliente #{_clienteID}: {_nombre}, Cédula: {_cedula}, Edad: {_edad}";
        }

        public bool ValidarClave(string claveIngresada)
        {
            return _clave == claveIngresada;
        }

    }
}
