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
    public partial class Registro : Form
    {
        private string tipoUsuario;
        private string Sqlstring = "Data Source=localhost;Initial Catalog=CurrierPujols;Integrated Security=True";
        public Registro(string tipo)
        {
            InitializeComponent();
            tipoUsuario = tipo;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtEdad.Clear();
            txtCorreo.Clear();
            txtCedula.Clear();  
            txtDireccion.Clear();
            txtTelefono.Clear();
            txtClave.Clear();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            SqlConnection conexion = new SqlConnection(Sqlstring);
            conexion.Open();

            SqlCommand cmd = new SqlCommand("INSERT INTO Cliente (Nombre, Edad, Correo, Cedula, Direccion, Telefono, Clave) VALUES (@Nombre, @Edad, @Correo,@Cedula,@Direccion,@Telefono, @Clave)", conexion );
            cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
            cmd.Parameters.AddWithValue("@Edad", txtEdad.Text);
            cmd.Parameters.AddWithValue("@Correo", txtCorreo.Text);
            cmd.Parameters.AddWithValue("@Cedula", txtCedula.Text);
            cmd.Parameters.AddWithValue("@Direccion", txtDireccion.Text);
            cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text);
            cmd.Parameters.AddWithValue("@Clave", txtClave.Text);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Registro exitoso", "Registro", MessageBoxButtons.OK, MessageBoxIcon.Information);
            conexion.Close();
        }

        private void btnHome_Click(object sender, EventArgs e)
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
                    Form1 frmLogin = new Form1();
                    frmLogin.Show();
                    break;
            }

            this.Hide();
        }
    }
    }