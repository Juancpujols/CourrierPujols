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
    public partial class DashboardGerentecs : Form
    {
        public DashboardGerentecs()
        {
            InitializeComponent();
        }

        private void button7_Click(object sender, EventArgs e)
        {   
            RegistroReclamacion registroReclamacion = new RegistroReclamacion("Gerente");
            registroReclamacion.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            RegistroPaquetes registroPaquetes = new RegistroPaquetes("Gerente");
            registroPaquetes.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            CobrarFactura cobrarFactura = new CobrarFactura("Gerente");
            cobrarFactura.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Registro registrarCliente = new Registro("Gerente");
            registrarCliente.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            RegistrarOperador registrarOperador = new RegistrarOperador();
             registrarOperador.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            RegistrarConductor registrar = new RegistrarConductor();
            registrar.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("¿Está seguro de que desea cerrar sesión?", "Cerrar sesión", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if(result == DialogResult.Yes) {
                Form1 form1 = new Form1();
                form1.Show();
                this.Hide();
            }
        }
    }
}
