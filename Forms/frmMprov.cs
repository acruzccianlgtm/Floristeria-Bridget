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
    public partial class frmMprov : Form
    {
        public frmMprov()
        {
            InitializeComponent();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            frmMenu menu = new frmMenu();
            menu.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmProveedor prov = new frmProveedor();
            prov.Show();
            this.Hide();
        }

        private void btnCompras_Click(object sender, EventArgs e)
        {
            frmOrdenCompra orden = new frmOrdenCompra();
            orden.Show();
            this.Hide();
        }
    }
}
