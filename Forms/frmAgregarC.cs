using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FloristeriaBridget.Forms
{
    public partial class frmAgregarC : Form
    {
        private readonly string conexion =
            "Server=localhost;Database=floristeria2;Trusted_Connection=True;";
        public frmAgregarC()
        {
            InitializeComponent();
        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            frmClientes clientes = new frmClientes();
            clientes.Show();
            this.Close();
        }

        private void btnsave_Click(object sender, EventArgs e)
        { 
            if (string.IsNullOrWhiteSpace(txtname.Text))
            {
                MessageBox.Show("El campo 'Nombre' es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtname.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtid.Text))
            {
                MessageBox.Show("El campo 'Identidad' es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtname.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtcell.Text))
            {
                MessageBox.Show("El campo 'Teléfono' es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtcell.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtcorreo.Text))
            {
                MessageBox.Show("El campo 'Correo' es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtcorreo.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtdir.Text))
            {
                MessageBox.Show("El campo 'Dirección' es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtdir.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtserv.Text))
            {
                MessageBox.Show("Debe especificar el 'Servicio Solicitado'.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtserv.Focus();
                return;
            }

            try
            {
                using (SqlConnection cn = new SqlConnection(conexion))
                {
                    cn.Open();

                    if (!Regex.IsMatch(txtcorreo.Text,
                        @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    {
                        MessageBox.Show("Ingrese un correo válido.");

                        txtcorreo.Focus();

                        return;
                    }

                    string sql = @"INSERT INTO Cliente (id_cliente, nombre, correo, telefono, servicio_solicitado, direccion, activo) 
                                   VALUES (@id_cliente,@nombre, @correo, @telefono, @servicio, @direccion, 1)";

                    using (SqlCommand cmd = new SqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@id_cliente", txtid.Text.Trim());
                        cmd.Parameters.AddWithValue("@nombre", txtname.Text.Trim());
                        cmd.Parameters.AddWithValue("@correo", txtcorreo.Text.Trim());
                        cmd.Parameters.AddWithValue("@telefono", txtcell.Text.Trim());
                        cmd.Parameters.AddWithValue("@servicio", txtserv.Text.Trim());
                        cmd.Parameters.AddWithValue("@direccion", txtdir.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Cliente guardado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ///this.DialogResult = DialogResult.OK;
                frmClientes cli = new frmClientes();
                cli.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el cliente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void txtserv_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) &&
             !char.IsWhiteSpace(e.KeyChar) &&
              e.KeyChar != ',' &&
             !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtid_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtname_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void txtcorreo_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
