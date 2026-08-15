using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ProyectoFinal1
{
    public partial class Form1 : Form
    {
        public string Sqlstring = "Data Source=localhost;Initial Catalog=CurrierPujols;Integrated Security=True";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            SqlConnection conexion = new SqlConnection(Sqlstring);
            conexion.Open();

            string correo = txtUsuario.Text;
            string clave = txtContraseña.Text;

            SqlCommand cmd = new SqlCommand("SELECT Nombre, ClienteId FROM cliente WHERE correo = @correo AND clave = @clave", conexion);

            cmd.Parameters.AddWithValue("@correo", correo);
            cmd.Parameters.AddWithValue("@clave", clave);


            SqlDataReader ClienteReader = cmd.ExecuteReader();

            if (ClienteReader.Read())
            {
                // Guardar datos en la sesión global
                SesionCliente.ClienteId = Convert.ToInt32(ClienteReader["ClienteId"]);
                SesionCliente.Nombre = ClienteReader["Nombre"].ToString();
                Dashboard dashboard = new Dashboard();
                dashboard.lblNombre.Text = SesionCliente.Nombre;
                dashboard.lblClienteId.Text = SesionCliente.ClienteId.ToString();
                dashboard.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos", "Error de inicio de sesión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            ClienteReader.Close();
            conexion.Close();



        }


        private void btnRegistrarse_Click(object sender, EventArgs e)
        {

            Registro registrarse = new Registro("Cliente");
            registrarse.Show();
            this.Hide();


        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show("Estas seguro que desea salir?", "CONFIRMACION", MessageBoxButtons.YesNo);

            if (resultado == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void checkBoxMostrarClave_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxMostrarClave.Checked)
            {
                txtContraseña.UseSystemPasswordChar = false;
            }
            else
            {
                txtContraseña.UseSystemPasswordChar = true;
            }
        }

        private void BtnLoginEmpleados_Click(object sender, EventArgs e)
        {
            LoginEmpleados loginEmpleados = new LoginEmpleados();
            loginEmpleados.Show();
            this.Hide();
        }
    }
}