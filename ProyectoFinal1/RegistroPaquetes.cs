using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoFinal1
{
    public partial class RegistroPaquetes : Form
    {
        string tipoUsuario;
        public RegistroPaquetes(string tipo)
        {
            InitializeComponent();
            tipoUsuario = tipo;
        }

        private void RegistroPaquetes_Load(object sender, EventArgs e)
        {

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtPeso.Clear();
            txtOrigen.Clear();
            txtDestino.Clear();
            txtDescripcion.Clear();
            txtIdmensajero.Clear();
            txtEstado.Clear();
         
        }

        private void button3_Click(object sender, EventArgs e)
        {
        switch(tipoUsuario)
            {
                case "Gerente":
                    DashboardGerentecs frmGerente = new DashboardGerentecs();
                    frmGerente.Show();
                    break;
                case "Operador":
                    DashboardOperador frmOperador = new DashboardOperador();
                    frmOperador.Show();
                    break;
                case "Mensajero":
                    DashboardMensajero frmMensajero = new DashboardMensajero();
                    frmMensajero.Show();
                    break;
            }
            this.Hide();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            double peso = Convert.ToDouble(txtPeso.Text);
            string origen = txtOrigen.Text;
            string destino = txtDestino.Text;
            string descripcion = txtDescripcion.Text;
            string Estado = txtEstado.Text;
            int idMensajero = Convert.ToInt32(txtIdmensajero.Text);
            int idCliente = Convert.ToInt32(txtClienteId.Text);

            string sqlruta = "DATA SOURCE=localhost;INITIAL CATALOG=CurrierPujols;INTEGRATED SECURITY=TRUE";
            SqlConnection conexion = new SqlConnection(sqlruta);

            conexion.Open();

            SqlCommand cmd = new SqlCommand("INSERT INTO Paquetes (Peso, DireccionOrigen, DireccionDestino, Descripcion, MensajeroId, Estado, ClienteId) VALUES (@Peso, @Origen, @Destino, @Descripcion, @IdMensajero, @Estado, @IdCliente)", conexion);

            cmd.Parameters.AddWithValue("@Peso", peso);
            cmd.Parameters.AddWithValue("@Origen", origen);
            cmd.Parameters.AddWithValue("@Destino", destino);
            cmd.Parameters.AddWithValue("@Descripcion", descripcion);
            cmd.Parameters.AddWithValue("@IdMensajero", idMensajero);
            cmd.Parameters.AddWithValue("@Estado", Estado);
            cmd.Parameters.AddWithValue("@IdCliente", idCliente);
          

            int resultado =  cmd.ExecuteNonQuery();

            if (resultado == 1)
            {
                MessageBox.Show("Datos registrados exitosamente");
            }
            else
            {
                MessageBox.Show("No fueron registrados los datos");
            }
         
            conexion.Close();
        }
    }
}
