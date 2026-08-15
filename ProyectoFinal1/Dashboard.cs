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
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();

            form1.Show();
            this.Hide();


        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            RegistroReclamacion registroReclamacion = new RegistroReclamacion("Mensajero");
            registroReclamacion.Show();
            this.Hide();
        }

        private void btnPaquetes_Click(object sender, EventArgs e)
        {
            string query = "SELECT * FROM Paquetes WHERE ClienteId = @ClienteId";

            using (SqlConnection conn = new SqlConnection("Data Source=localhost;Initial Catalog=CurrierPujols;Integrated Security=True"))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ClienteId", SesionCliente.ClienteId);
                conn.Open();

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string query = "SELECT * FROM Reclamaciones WHERE ClienteId = @ClienteId";

            using (SqlConnection conn = new SqlConnection("Data Source=localhost;Initial Catalog=CurrierPujols;Integrated Security=True"))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ClienteId", SesionCliente.ClienteId);
                conn.Open();

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }

        }

        private void btnHistorico_Click(object sender, EventArgs e)

        {
            string query = @"
        SELECT 'Paquete' AS Tipo, p.PaqueteId AS ID, p.ClienteId, p.Estado,
               p.Descripcion AS Concepto, p.Peso AS Monto, p.DireccionOrigen, p.DireccionDestino
        FROM Paquetes p
        UNION ALL
        SELECT 'Factura' AS Tipo, f.FacturaId AS ID, f.ClienteId, f.Estado,
               f.Concepto, f.Monto, NULL AS DireccionOrigen, NULL AS DireccionDestino
        FROM Factura f
        UNION ALL
        SELECT 'Reclamacion' AS Tipo, r.ReclamacionId AS ID, r.ClienteId, r.Estado,
               r.Descripcion AS Concepto, NULL AS Monto, NULL AS DireccionOrigen, NULL AS DireccionDestino
        FROM Reclamaciones r";

            using (SqlConnection conn = new SqlConnection("Data Source=localhost;Initial Catalog=CurrierPujols;Integrated Security=True"))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            {
                string query = @"SELECT FacturaId, ClienteId, Fecha, Monto, Estado, Concepto
                     FROM Factura
                     WHERE Estado = 'Pagada'";

                using (SqlConnection conn = new SqlConnection("Data Source=localhost;Initial Catalog=CurrierPujols;Integrated Security=True"))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
        }
    }
}