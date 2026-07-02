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
    public partial class FrmEditarProveedor : Form
    {
       
        int idProveedor;


        public FrmEditarProveedor(int id)
        {
            InitializeComponent();

            idProveedor = id;
        }

        private void FrmEditarProveedor_Load(object sender, EventArgs e)
        {

        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            frmProveedor prov = new frmProveedor();
            prov.ShowDialog();
            this.Hide();
        }

        private void txtprod_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void txtobs_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void txtdir_TextChanged(object sender, EventArgs e)
        {

        }
    }

}
