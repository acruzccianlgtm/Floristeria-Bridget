using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FloristeriaBridget.Forms
{
    public partial class frmVentas : Form
    {
        public frmVentas()
        {
            InitializeComponent();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void btnventa_Click(object sender, EventArgs e)
        {

        }

        private void btndia_Click(object sender, EventArgs e)
        {

        }

        private void btnventa_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            FrmRegistroVenta regis = new FrmRegistroVenta();
            regis.ShowDialog();
            this.Show();
        }

        private void btnmenu_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmMenu menu = new frmMenu();
            menu.ShowDialog();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmVentasDiarias vdia = new FrmVentasDiarias();
            vdia.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FrmVentasMensuales vmen = new FrmVentasMensuales();
            vmen.Show();
            this.Close();
        }
    }
}
