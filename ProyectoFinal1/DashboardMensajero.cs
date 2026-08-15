using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic;
using System.Windows.Forms;

namespace ProyectoFinal1
{
    public partial class DashboardMensajero : Form
    {
        public DashboardMensajero()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show("¿Está seguro que desea cerrar sesión?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultado == DialogResult.Yes)
            {
                Form1 form1 = new Form1();
                form1.Show();
                this.Hide();
            }
        }

        private void DashboardMensajero_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string mensajeroIdText = lblMensajeroId.Text; 

            string query = @"SELECT p.PaqueteID, p.Peso, p.Descripcion, p.Estado, 
                            p.DireccionOrigen, p.DireccionDestino,
                            c.Nombre, c.Telefono
                     FROM Paquetes p
                     INNER JOIN Cliente c ON p.ClienteID = c.ClienteID
                     WHERE p.MensajeroID = @MensajeroID";

            using (SqlConnection conn = new SqlConnection("Data Source=localhost;Initial Catalog=CurrierPujols;Integrated Security=True"))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@MensajeroID", mensajeroIdText);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
       
            if (string.IsNullOrWhiteSpace(txtPaqueteId.Text))
            {
                MessageBox.Show("Por favor escribe el ID del paquete.");
                return;
            }

            int paqueteId = Convert.ToInt32(txtPaqueteId.Text);


            string nuevoEstado = Microsoft.VisualBasic.Interaction.InputBox(
                "Escribe el nuevo estado para el paquete:",
                "Cambiar Estado",
                "Entregado" 
            );

            if (string.IsNullOrWhiteSpace(nuevoEstado))
            {
                MessageBox.Show("No se ingresó ningún estado.");
                return;
            }


            string query = @"UPDATE Paquetes 
                     SET Estado = @Estado 
                     WHERE PaqueteID = @PaqueteID";

            using (SqlConnection conn = new SqlConnection("Data Source=localhost;Initial Catalog=CurrierPujols;Integrated Security=True"))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Estado", nuevoEstado);
                cmd.Parameters.AddWithValue("@PaqueteID", paqueteId);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                conn.Close();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("El estado del paquete fue actualizado correctamente");
                }
                else
                {
                    MessageBox.Show("No se encontró el paquete con ese IDs");
                }
            }
        }
    }
}
