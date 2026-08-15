using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinal1
{
    public class Factura
    {
        public int _facturaID;
        public int _clienteID;
        public DateTime _fecha;
        public Double _monto;
        public string _estado;
        public string _concepto;

        public Factura(int facturaID, int clienteID, DateTime fecha, Double monto, string estado, string concepto)
        {
            _facturaID = facturaID;
            _clienteID = clienteID;
            _fecha = fecha;
            _monto = monto;
            _estado = estado;
            _concepto = concepto;
        }
        public double CalcularImpuesto(double porcentaje)
        {
            return _monto * porcentaje;
        }

        public string Resumen()
        {
            return $"Factura #{_facturaID}, Monto: {_monto}, Concepto: {_concepto}";
        }
    }
}
