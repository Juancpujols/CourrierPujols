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
    public partial class LoginEmpleados : Form
    {
        public LoginEmpleados()
        {
            InitializeComponent();
        }

        private void btnSalirEmpleados_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("¿Está seguro de que desea salir?", "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes) {
                Application.Exit();
            }
        }

        private void btnEntrarEmpleados_Click(object sender, EventArgs e)
        {
                string rutaSql = "Data Source=localhost;Initial Catalog=CurrierPujols;Integrated Security=True";

                using (SqlConnection conexion = new SqlConnection(rutaSql))
                {
                    conexion.Open();

                    string correo = txtCorreoEmpleado.Text;
                    string clave = txtContrasenaEmpleado.Text;

                  
                    SqlCommand cmdGerente = new SqlCommand( "SELECT GerenteId, Nombre, SucursalId, Telefono, Tipo FROM Gerente WHERE Correo=@Correo AND Clave=@Clave", conexion);

                    cmdGerente.Parameters.AddWithValue("@Correo", correo);
                    cmdGerente.Parameters.AddWithValue("@Clave", clave);

                    SqlDataReader readerGerente = cmdGerente.ExecuteReader();

                    if (readerGerente.Read())
                    {
                        string idGerente = readerGerente["GerenteId"].ToString();
                        string nombreGerente = readerGerente["Nombre"].ToString();
                        string sucursalId = readerGerente["SucursalId"].ToString();
                        string telefonoGerente = readerGerente["Telefono"].ToString();


                        DashboardGerentecs frm = new DashboardGerentecs();

                        frm.lblGerenteId.Text = idGerente;
                        frm.lblNombregerente.Text = nombreGerente;
                        frm.lblSucursalId.Text = sucursalId;
                        frm.lblTelefono.Text = telefonoGerente;

                        readerGerente.Close();
                        frm.Show();
                        this.Hide();
                        return;
                    }
                    readerGerente.Close();

         
                    SqlCommand cmdOperador = new SqlCommand("SELECT OperadorId, Nombre, Tipo FROM Operador WHERE Correo=@Correo AND Clave=@Clave", conexion);

                    cmdOperador.Parameters.AddWithValue("@Correo", correo);
                    cmdOperador.Parameters.AddWithValue("@Clave", clave);

                    SqlDataReader readerOperador = cmdOperador.ExecuteReader();

                    if (readerOperador.Read())
                    {
                        string idOperador = readerOperador["OperadorId"].ToString();
                        string nombreOperador = readerOperador["Nombre"].ToString();


                        DashboardOperador frm = new DashboardOperador();

                        frm.lblIdOperador.Text = idOperador;
                        frm.lblNombreOperador.Text = nombreOperador;

                        readerOperador.Close();
                        frm.Show();
                        this.Hide();
                        return;
                    }
                    readerOperador.Close();

                    SqlCommand cmdMensajero = new SqlCommand( "SELECT MensajeroId, Nombre, Edad, Tipo FROM Mensajero WHERE Correo=@Correo AND Clave=@Clave", conexion);

                    cmdMensajero.Parameters.AddWithValue("@Correo", correo);
                    cmdMensajero.Parameters.AddWithValue("@Clave", clave);

                    SqlDataReader readerMensajero = cmdMensajero.ExecuteReader();

                    if (readerMensajero.Read())
                    {
                        string idMensajero = readerMensajero["MensajeroId"].ToString();
                        string nombreMensajero = readerMensajero["Nombre"].ToString();
                        string edadMensajero = readerMensajero["Edad"].ToString();

                    DashboardMensajero frm = new DashboardMensajero();

                        frm.lblMensajeroId.Text = idMensajero;
                        frm.lblNombre.Text = nombreMensajero;
                        frm.lblEdad.Text = edadMensajero;

                        readerMensajero.Close();
                        frm.Show();
                        this.Hide();
                        return;
                    }
                    readerMensajero.Close();

    
                    MessageBox.Show("Usuario o contraseña incorrectos");
                }
            }
  private void chkMostrarClave_CheckedChanged(object sender, EventArgs e)
        {
            
                if (chkMostrarClave.Checked)
                {
                    txtContrasenaEmpleado.UseSystemPasswordChar = false;
                }
                else
            { 
                    txtContrasenaEmpleado.UseSystemPasswordChar = true;
                }
            }
        }
    }

 

