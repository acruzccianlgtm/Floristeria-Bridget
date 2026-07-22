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
using System.Text.RegularExpressions;

namespace FloristeriaBridget.Forms
{
    public partial class nuevoProvedor : Form
    {
        public nuevoProvedor()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmProveedor prov = new frmProveedor();
            prov.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtname.Text = "";
            txtcell.Text = "";
            txtcorreo.Text = "";
            txtdir.Text = "";
            txtobs.Text = "";
            txtprod.Text = "";
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            if (txtname.Text.Trim() == "" ||
        txtcell.Text.Trim() == "" ||
        txtcorreo.Text.Trim() == "" ||
        txtdir.Text.Trim() == "" ||
        txtprod.Text.Trim() == "" ||
        txtobs.Text.Trim() == "")
            {
                MessageBox.Show("Debe completar todos los campos.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection cn = new SqlConnection(
                    "Server=localhost;Database=floristeria2;Trusted_Connection=True;"))
                {
                    cn.Open();

                    if (!Regex.IsMatch(txtcorreo.Text,
                        @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    {
                        MessageBox.Show("Ingrese un correo válido.");

                        txtcorreo.Focus();

                        return;
                    }

                    string sql = @"INSERT INTO Proveedor
                          (nombre_proveedor,
                           telefono_proveedor,
                           correo_proveedor,
                           direccion_proveedor,
                           productos,
                           observaciones,
                           estado)
                          VALUES
                          (@nombre,
                           @telefono,
                           @correo,
                           @direccion,
                           @productos,
                           @observaciones,
                           @estado)";

                    SqlCommand cmd = new SqlCommand(sql, cn);

                    cmd.Parameters.AddWithValue("@nombre", txtname.Text.Trim());
                    cmd.Parameters.AddWithValue("@telefono", txtcell.Text.Trim());
                    cmd.Parameters.AddWithValue("@correo", txtcorreo.Text.Trim());
                    cmd.Parameters.AddWithValue("@direccion", txtdir.Text.Trim());
                    cmd.Parameters.AddWithValue("@productos", txtprod.Text.Trim());
                    cmd.Parameters.AddWithValue("@observaciones", txtobs.Text.Trim());
                    cmd.Parameters.AddWithValue("@estado", true);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Proveedor registrado correctamente.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar:\n" + ex.Message);
            }
        }

        private void txtname_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) &&
       !char.IsWhiteSpace(e.KeyChar) &&
       !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtcell_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtprod_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) &&
            !char.IsWhiteSpace(e.KeyChar) &&
             e.KeyChar != ',' &&
            !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtobs_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtdir_KeyPress(object sender, KeyPressEventArgs e)
        {

        }
    }
}
