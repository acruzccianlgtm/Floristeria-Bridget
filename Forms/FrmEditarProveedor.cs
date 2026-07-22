using FloristeriaBridget.Classes;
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
    public partial class FrmEditarProveedor : Form
    {
        private readonly string conexion =
        "Server=localhost;Database=floristeria2;Trusted_Connection=True;";

        int idProveedor;
        public FrmEditarProveedor(int id)
        {
            InitializeComponent();

            idProveedor = id;

            CargarProveedor();
        }

        private void CargarProveedor()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                string sql = @"SELECT *
                       FROM Proveedor
                       WHERE id_proveedor=@id";

                SqlCommand cmd = new SqlCommand(sql, cn);

                cmd.Parameters.AddWithValue("@id", idProveedor);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtnombre.Text = dr["nombre_proveedor"].ToString();

                    txtcel.Text = dr["telefono_proveedor"].ToString();

                    txtcorreo.Text = dr["correo_proveedor"].ToString();

                    txtdir.Text = dr["direccion_proveedor"].ToString();

                    txtprod.Text = dr["productos"].ToString();

                    txtobs.Text = dr["observaciones"].ToString();
                }

                dr.Close();
            }
        }
        private void FrmEditarProveedor_Load(object sender, EventArgs e)
        {

        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            frmProveedor prov = new frmProveedor();
            prov.Show();
            this.Close();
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

        private void btnsave_Click(object sender, EventArgs e)
        {
            if (txtnombre.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el nombre.");
                txtnombre.Focus();
                return;
            }

            if (txtcel.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el teléfono.");
                txtcel.Focus();
                return;
            }

            if (txtcel.Text.Length != 8)
            {
                MessageBox.Show("El teléfono debe tener 8 dígitos.");
                txtcel.Focus();
                return;
            }

            if (!Regex.IsMatch(txtcorreo.Text,
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Correo inválido.");

                txtcorreo.Focus();

                return;
            }


            try
            {
                using (SqlConnection cn = new SqlConnection(conexion))
                {
                    cn.Open();

                    string sql = @"UPDATE Proveedor
                           SET nombre_proveedor=@nombre,
                               telefono_proveedor=@telefono,
                               correo_proveedor=@correo,
                               direccion_proveedor=@direccion,
                               productos=@productos,
                               observaciones=@observaciones
                           WHERE id_proveedor=@id";

                    SqlCommand cmd = new SqlCommand(sql, cn);

                    cmd.Parameters.AddWithValue("@nombre", txtnombre.Text.Trim());

                    cmd.Parameters.AddWithValue("@telefono", txtcel.Text.Trim());

                    cmd.Parameters.AddWithValue("@correo", txtcorreo.Text.Trim());

                    cmd.Parameters.AddWithValue("@direccion", txtdir.Text.Trim());

                    cmd.Parameters.AddWithValue("@productos", txtprod.Text.Trim());

                    cmd.Parameters.AddWithValue("@observaciones", txtobs.Text.Trim());

                    cmd.Parameters.AddWithValue("@id", idProveedor);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Proveedor actualizado correctamente.");

                DialogResult = DialogResult.OK;

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }

}
