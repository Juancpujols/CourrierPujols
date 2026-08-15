using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinal1
{
    internal class Pagos
    {
        public int _id { get; set; }
        public double _total { get; set; }
        public string _concepto { get; set; }
        public DateTime _fecha { get; set; } = DateTime.Now;
        public string _metodo { get; set; }

        public Pagos(int id, double total, string concepto, DateTime fecha, string metodo)
        {
            _id = id;
            _total = total;
            _concepto = concepto;
            _fecha = fecha;
            _metodo = metodo;
        }
        public string MostrarPago()
        {
            return $"Pago #{_id}, Total: {_total}, Método: {_metodo}, Concepto: {_concepto}, Fecha: {_fecha}";
        }

        public bool EsPagoMayor(double montoComparar)
        {
            return _total > montoComparar;
        }
    }
}
