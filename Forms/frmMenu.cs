using FloristeriaBridget.Forms;
using FloristLogin;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FloristeriaBridget
{
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
        }

        private void btninventario_Click(object sender, EventArgs e)
        {
            FrmInventario inv = new FrmInventario();
            inv.Show();
            this.Hide(); 
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            FrmLogin log = new FrmLogin();
            log.Show();
            this.Hide();
        }

        private void btnventas_Click(object sender, EventArgs e)
        {
            frmVentas ventas = new frmVentas();
            ventas.Show();
            this.Hide();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            FrmListaEmpleados emp = new FrmListaEmpleados();
            emp.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnproveedores_Click(object sender, EventArgs e)
        {
            frmMprov prov = new frmMprov();
            prov.Show();
            this.Hide();
        }

        private void btnclientes_Click(object sender, EventArgs e)
        {
            frmClientes clientes = new frmClientes();
            clientes.Show();
            this.Hide();
        }
    }
}
