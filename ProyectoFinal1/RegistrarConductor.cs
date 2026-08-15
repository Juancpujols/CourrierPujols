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
    public partial class RegistrarConductor : Form
    {
        public RegistrarConductor()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DashboardGerentecs dashboardGerentecs = new DashboardGerentecs();
            dashboardGerentecs.Show ();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtVehiculo.Clear();
            txtTipo.Clear();
            txtTelefono.Clear();
            txtSucursalId.Clear();
            txtNombre.Clear();
            txtEdad.Clear();   
            txtDireccion.Clear();
            txtCorreo.Clear();  
            txtClave.Clear();
            txtCedula.Clear();
            txtApellido.Clear();
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string conexion = "Data Source=localhost;Initial Catalog=CurrierPujols;Integrated Security=True";
            SqlConnection conn = new SqlConnection(conexion);
            conn.Open();

            string nombre = txtNombre.Text;
            string apellido = txtApellido.Text;
            string cedula = txtCedula.Text;
            string vehiculo = txtVehiculo.Text;
            string tipo = txtTipo.Text; 
            string telefono = txtTelefono.Text;
            int sucursalId = int.Parse(txtSucursalId.Text);
            int edad = int.Parse(txtEdad.Text);
            string direccion = txtDireccion.Text;
            string correo = txtCorreo.Text;
            string clave = txtClave.Text;

            SqlCommand cmd = new SqlCommand("INSERT INTO Mensajero (Nombre, Apellido, Cedula, Vehiculo, Tipo, Telefono, SucursalId, Edad, Direccion, Correo, Clave) VALUES (@nombre, @apellido, @cedula, @vehiculo, @tipo, @telefono, @sucursalId, @edad, @direccion, @correo, @clave)", conn);

            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@apellido", apellido);
            cmd.Parameters.AddWithValue("@cedula", cedula);
            cmd.Parameters.AddWithValue("@vehiculo", vehiculo);
            cmd.Parameters.AddWithValue("@tipo", tipo);
            cmd.Parameters.AddWithValue("@telefono", telefono);
            cmd.Parameters.AddWithValue("@sucursalId", sucursalId);
            cmd.Parameters.AddWithValue("@edad", edad);
            cmd.Parameters.AddWithValue("@direccion", direccion);
            cmd.Parameters.AddWithValue("@correo", correo);
            cmd.Parameters.AddWithValue("@clave", clave);

            cmd.ExecuteNonQuery();
            MessageBox.Show("Registro agregado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            conn.Close();

        }
    }
}
