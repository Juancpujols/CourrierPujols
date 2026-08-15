using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinal1
{
    public class Sucursal
    {
        public int _Sucursalid {  get; set; }
        public string  _nombre { get; set; }
        public string _direccion { get; set; }
        public string _telefono { get; set; }
        public string _gerenteId { get; set; }
        
        public Sucursal (int id, string nombre, string direccion, string telefono, string gerente)
        {
            _Sucursalid = id;
            _nombre = nombre;
            _direccion = direccion;
            _telefono = telefono;
            _gerenteId = gerente;
        }
        public string MostrarSucursal()
        {
                return $"Sucursal {_nombre}, Dirección: {_direccion}, Tel: {_telefono}, Gerente: {_gerenteId}";
        }    

        public bool TieneGerente()
        {
            return !string.IsNullOrEmpty(_gerenteId);
        }
        public string MostrarGerente()
        {
            return $"Gerente asignado: {_gerenteId}";
        }
    }
}
