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
using Microsoft.VisualBasic;

namespace ProyectoFinal1
{
    public partial class CobrarFactura : Form
    {
        private string rolUsuario;
        public CobrarFactura(string tipo)
        {

            InitializeComponent();
            rolUsuario = tipo;
        }

        private void btnAtras_Click(object sender, EventArgs e)
        {
            {
                if (rolUsuario == "Operador")
                {
                    DashboardOperador dashboardOperador = new DashboardOperador();
                    dashboardOperador.Show();
                }
                else if (rolUsuario  == "Gerente")
                {
                    DashboardGerentecs dashboardGerente = new DashboardGerentecs();
                    dashboardGerente.Show();
                }

                this.Hide();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string input = Interaction.InputBox("Ingrese el número de factura:", "Buscar Factura", "");
            if (string.IsNullOrWhiteSpace(input)) return;

            int facturaId = Convert.ToInt32(input);

            string query = @"SELECT f.FacturaId, f.Monto, f.Estado, p.Peso
                     FROM Factura f
                     INNER JOIN Paquetes p ON f.PaqueteId = p.PaqueteId
                     WHERE f.FacturaId = @FacturaId";

            using (SqlConnection conn = new SqlConnection("Data Source=localhost;Initial Catalog=CurrierPujols;Integrated Security=True"))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@FacturaId", facturaId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    decimal monto = Convert.ToDecimal(dt.Rows[0]["Monto"]);
                    decimal peso = Convert.ToDecimal(dt.Rows[0]["Peso"]);
                    string estado = dt.Rows[0]["Estado"].ToString();

                    MessageBox.Show($"Factura #{facturaId}\nMonto: {monto}\nPeso: {peso} lbs\nEstado: {estado}");
                }
                else
                {
                    MessageBox.Show("Factura no encontrada");
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string input = Interaction.InputBox("Ingrese el número de factura a cobrar:", "Cobrar Factura", "");
            if (string.IsNullOrWhiteSpace(input)) return;

            int facturaId = Convert.ToInt32(input);

          
            string montoInput = Interaction.InputBox("Ingrese el monto a pagar:", "Cobrar Factura", "");
            if (string.IsNullOrWhiteSpace(montoInput)) return;

            decimal montoPagado = Convert.ToDecimal(montoInput);

            string query = @"UPDATE Factura
                     SET Estado = 'Pagada', Monto = @MontoPagado
                     WHERE FacturaId = @FacturaId";

            using (SqlConnection conn = new SqlConnection("Data Source=localhost;Initial Catalog=CurrierPujols;Integrated Security=True"))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@MontoPagado", montoPagado);
                cmd.Parameters.AddWithValue("@FacturaId", facturaId);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show(rowsAffected > 0 ? "Factura cobrada " : "No se encontró la factura ");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string input = Interaction.InputBox("Ingrese el número de factura a cancelar:", "Cancelar Factura", "");
            if (string.IsNullOrWhiteSpace(input)) return;

            int facturaId = Convert.ToInt32(input);

            string query = @"UPDATE Factura
                     SET Estado = 'Cancelada'
                     WHERE FacturaId = @FacturaId";

            using (SqlConnection conn = new SqlConnection("Data Source=localhost;Initial Catalog=CurrierPujols;Integrated Security=True"))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@FacturaId", facturaId);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show(rowsAffected > 0 ? "Factura cancelada " : "No se encontró la factura ");
            }
        }
    }
}
