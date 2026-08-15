using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinal1
{
    public class Reclamaciones
    {
        public int _reclamacionID;
        public int _clienteID;
        public DateTime _fecha;
        public string _clienteName;
        public int _PaqueteID;
        public string _descripcion;
        public string _Estado;

        public Reclamaciones (int reclamacionID, int clienteID, DateTime fecha, string clienteName, int paqueteID, string descripcion, string estado)
        {
            _reclamacionID = reclamacionID;
            _clienteID = clienteID;
            _fecha = fecha;
            _clienteName = clienteName;
            _PaqueteID = paqueteID;
            _descripcion = descripcion;
            _Estado = estado;
        }
        public string MostrarReclamacion()
        {
            return $"Reclamación #{_reclamacionID} del cliente {_clienteName}, Estado: {_Estado}";
        }
        public int DiasDesdeReclamo() // si pasa de 5 cias pienso ponerle en alta prioridad
        {
            return (DateTime.Now - _fecha).Days;
        }

        public string Detalle()
        {
            return $"Reclamación #{_reclamacionID} sobre paquete {_PaqueteID}: {_descripcion}";
        }

        public void CambiarEstado(string nuevoEstado)
        {
            _Estado = nuevoEstado;
        }
    }
}
