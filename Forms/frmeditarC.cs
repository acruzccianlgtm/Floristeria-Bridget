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
    public partial class frmeditarC : Form
    {
        private long idCliente;

        private string conexion =
            "Server=localhost;Database=floristeria2;Trusted_Connection=True;";

        public frmeditarC(long id)
        {
            InitializeComponent();
            this.idCliente = id;

            CargarCliente();
        }

        private void CargarCliente()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                string sql = @"SELECT *
                               FROM Cliente
                               WHERE id_cliente = @id";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@id", idCliente);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            txtname.Text = dr["nombre"].ToString();
                            txtcorreo.Text = dr["correo"].ToString();
                            txtcell.Text = dr["telefono"].ToString();
                            txtserv.Text = dr["servicio_solicitado"].ToString();
                            txtdir.Text = dr["direccion"].ToString();
                        }
                    }
                }
            }
        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void frmeditarC_Load(object sender, EventArgs e)
        {
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtname.Text))
            {
                MessageBox.Show("El campo 'Nombre' es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                    string sql = @"UPDATE Cliente 
                                   SET nombre = @nombre, 
                                       correo = @correo, 
                                       telefono = @telefono, 
                                       servicio_solicitado = @servicio, 
                                       direccion = @direccion 
                                   WHERE id_cliente = @id";

                    using (SqlCommand cmd = new SqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@nombre", txtname.Text.Trim());
                        cmd.Parameters.AddWithValue("@correo", txtcorreo.Text.Trim());
                        cmd.Parameters.AddWithValue("@telefono", txtcell.Text.Trim());
                        cmd.Parameters.AddWithValue("@servicio", txtserv.Text.Trim());
                        cmd.Parameters.AddWithValue("@direccion", txtdir.Text.Trim());
                        cmd.Parameters.AddWithValue("@id", idCliente);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Cliente guardado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                frmClientes cli = new frmClientes();
                this.Close();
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

        private void txtname_TextChanged(object sender, EventArgs e)
        {

        }
    }//no se toca
}