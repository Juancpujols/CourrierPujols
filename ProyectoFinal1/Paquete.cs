using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinal1
{
    public class Paquete
    {
        public int _PaqueteId { get; set; }
        public double _peso { get; set; }
        public string _direccionOrigen { get; set; }
        public string _direccionDestino { get; set; }
        public string _descripcion { get; set; }
        public string _MensajeroId { get; set; }
        public string _estado { get; set; }

        public Paquete(int id, double peso, string direccionOrigen, string direccionDestino, string descripcion, string mensajeroId, string estado)
        {
                _PaqueteId = id;
                _peso = peso;
                _direccionOrigen = direccionOrigen;
                _direccionDestino = direccionDestino;
                _descripcion = descripcion;
                _MensajeroId = mensajeroId;
                _estado = estado;
            }
        public double CalcularCosto(double tarifaPorLB)
        {
            return _peso * tarifaPorLB;
        }

        public bool EsPesado()
        {
            return _peso > 20; 
        }
    }
}
