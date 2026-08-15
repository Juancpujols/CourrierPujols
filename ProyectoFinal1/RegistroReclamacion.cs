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
    public partial class RegistroReclamacion : Form
    {
        private string tipoUsuario;

        public RegistroReclamacion(string tipo)
        {
            InitializeComponent();
            tipoUsuario = tipo;
        }

        private void btnAtras_Click(object sender, EventArgs e)
        {
            switch (tipoUsuario)
            {
                case "Gerente":
                    DashboardGerentecs frmGerente = new DashboardGerentecs();
                    frmGerente.Show();
                    break;

                case "Operador":
                    DashboardOperador frmOperador = new DashboardOperador();
                    frmOperador.Show();
                    break;


                default:
                    Dashboard frmDashboard = new Dashboard();
                    frmDashboard.Show();
                    break;


            }

            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtPaqueteId.Clear();
            txtDescripcion.Clear();
            txtEstado.Clear();
            txtFecha.Clear();
            txtNombre.Clear();
            txtIdCliente.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string sqlruta = "DATA SOURCE=localhost;INITIAL CATALOG=CurrierPujols;INTEGRATED SECURITY=TRUE";
            SqlConnection conexion = new SqlConnection(sqlruta);
            conexion.Open();

            string paqueteId = txtPaqueteId.Text;
            string descripcion = txtDescripcion.Text;
            string estado = txtEstado.Text;
            string fecha = txtFecha.Text;
            string nombre = txtNombre.Text;
            string idCliente = txtIdCliente.Text;

            SqlCommand cmd = new SqlCommand("INSERT INTO Reclamaciones (PaqueteId, Descripcion, Estado, Fecha, ClienteNombre, ClienteId) VALUES (@PaqueteId, @Descripcion, @Estado, @Fecha, @Nombre, @ClienteId)", conexion);
            
            cmd.Parameters.AddWithValue("@PaqueteId", paqueteId);
            cmd.Parameters.AddWithValue("@Descripcion", descripcion);
            cmd.Parameters.AddWithValue("@Estado", estado);
            cmd.Parameters.AddWithValue("@Fecha", fecha);
            cmd.Parameters.AddWithValue("@Nombre", nombre);
            cmd.Parameters.AddWithValue("@ClienteId", idCliente);

            cmd.ExecuteNonQuery();  
            conexion.Close();

            MessageBox.Show("Reclamación registrada exitosamente", "Registro", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
