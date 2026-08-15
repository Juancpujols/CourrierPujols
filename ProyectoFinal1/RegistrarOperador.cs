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
    public partial class RegistrarOperador : Form
    {
        public RegistrarOperador()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DashboardGerentecs dashboardGerentecs = new DashboardGerentecs();
            dashboardGerentecs.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtApellido.Clear();
            txtCedula.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();
            txtEdad.Clear();
            txtNombre.Clear();
            txtCorreo.Clear();
            txtClave.Clear();
            txtSucursalId.Clear();  
            txtTelefono.Clear();
            txtTipo.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string conexion = "Data Source=localhost;Initial Catalog=CurrierPujols;Integrated Security=True";
            SqlConnection conn = new SqlConnection(conexion);

            conn.Open();

            string nombre = txtNombre.Text;
            string apellido = txtApellido.Text;
            string correo = txtCorreo.Text;
            string direccion = txtDireccion.Text;
            int edad = int.Parse(txtEdad.Text);
            string clave = txtClave.Text;
            string cedula = txtCedula.Text;
           string telefono = txtTelefono.Text;
            string tipo = txtTipo.Text;
            int sucursalId = int.Parse(txtSucursalId.Text);


            SqlCommand cmd = new SqlCommand("INSERT INTO Operador (Nombre, Apellido, Correo, Direccion, Edad, Clave, Cedula, Telefono, Tipo, SucursalId) VALUES (@Nombre, @Apellido, @Correo, @Direccion, @Edad, @Clave, @Cedula, @Telefono, @Tipo, @SucursalId)", conn);
            cmd.Parameters.AddWithValue("@Nombre", nombre);
            cmd.Parameters.AddWithValue("@Apellido", apellido);
            cmd.Parameters.AddWithValue("@Correo", correo);
            cmd.Parameters.AddWithValue("@Direccion", direccion);
            cmd.Parameters.AddWithValue("@Edad", edad);
            cmd.Parameters.AddWithValue("@Clave", clave);
            cmd.Parameters.AddWithValue("@Cedula", cedula);
            cmd.Parameters.AddWithValue("@Telefono", telefono);
            cmd.Parameters.AddWithValue("@Tipo", tipo);
            cmd.Parameters.AddWithValue("@SucursalId", sucursalId);
            int ReaderOperador = cmd.ExecuteNonQuery();

            if (ReaderOperador > 0)
            {
                MessageBox.Show("Operador registrado exitosamente.");
                button2_Click(sender, e);
            }
            else
            {
                MessageBox.Show("Error al registrar el operador.");
            }
            conn.Close();
        }
    }
}
