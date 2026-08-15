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
    public partial class DashboardOperador : Form
    {
        public DashboardOperador()
        {
            InitializeComponent();
        }

        private void DashboardOperador_Load(object sender, EventArgs e)
        {

        }

        private void btnAtras_Click(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Registro RegistrarCliente = new Registro("Operador");
            RegistrarCliente.Show();
            this.Hide();
        }

        private void btnPaquetes_Click(object sender, EventArgs e)
        {

            RegistroPaquetes registrarPaquetes = new RegistroPaquetes("Operador");
            registrarPaquetes.Show();
            this.Hide();

        }

        private void btnReclamaciones_Click(object sender, EventArgs e)
        {
            RegistroReclamacion registrarReclamacion = new RegistroReclamacion("Operador");
            registrarReclamacion.Show();
            this.Hide();
        }

        private void btnFactura_Click(object sender, EventArgs e)
        {
            CobrarFactura cobrarFactura = new CobrarFactura("Operador");
            cobrarFactura.Show();
            this.Hide();
        }
    }
}
