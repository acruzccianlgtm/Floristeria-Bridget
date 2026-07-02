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

namespace FloristeriaBridget.Forms
{
    public partial class frmProveedor : Form
    {
        string conexion = "Server=localhost;Database=floristeria2;Trusted_Connection=True;";

        public frmProveedor()
        {
            InitializeComponent();
        }

        private void frmProveedor_Load(object sender, EventArgs e)
        {
            CargarProveedores();

        }

        private void CargarProveedores()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(conexion))
                {
                    cn.Open();

                    string consulta = "SELECT * FROM Proveedor";

                    SqlDataAdapter da = new SqlDataAdapter(consulta, cn);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvProveedores.DataSource = dt;

                    // Botón Editar
                    if (!dgvProveedores.Columns.Contains("Editar"))
                    {
                        DataGridViewButtonColumn btnEditar = new DataGridViewButtonColumn();

                        btnEditar.Name = "Editar";
                        btnEditar.HeaderText = "Editar";
                        btnEditar.Text = "Editar";
                        btnEditar.UseColumnTextForButtonValue = true;

                        dgvProveedores.Columns.Add(btnEditar);


                    }


                    // Botón Estado
                    if (!dgvProveedores.Columns.Contains("Estado"))
                    {
                        DataGridViewButtonColumn btnEstado = new DataGridViewButtonColumn();

                        btnEstado.Name = "Estado";
                        btnEstado.HeaderText = "Estado";

                        // IMPORTANTE
                        btnEstado.UseColumnTextForButtonValue = false;

                        dgvProveedores.Columns.Add(btnEstado);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgvProveedores_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvProveedores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmMenu menu = new frmMenu();
            menu.ShowDialog();
            this.Hide();
        }

        private void dgvProveedores_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvProveedores.Columns[e.ColumnIndex].Name == "Estado")
            {

                bool activo = Convert.ToBoolean(
                    dgvProveedores.Rows[e.RowIndex]
                    .Cells["estado"].Value);


                if (activo)
                {
                    e.Value = "Desactivar";
                }
                else
                {
                    e.Value = "Activar";
                }
            }
        }
        private void dgvProveedores_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex < 0)
                return;


            string columna = dgvProveedores.Columns[e.ColumnIndex].Name;



            // BOTON EDITAR
            if (columna == "Editar")
            {

                bool activo = Convert.ToBoolean(
                dgvProveedores.Rows[e.RowIndex]
                .Cells["estado"].Value);



                if (!activo)
                {
                    MessageBox.Show(
                    "No puede editar un proveedor desactivado.");
                    return;
                }



                int id = Convert.ToInt32(
                dgvProveedores.Rows[e.RowIndex]
                .Cells["id_proveedor"].Value);



                // Abrir formulario editar
               FrmEditarProveedor frm = new FrmEditarProveedor(id);
                frm.ShowDialog();


                // Actualizar tabla después de editar
                CargarProveedores();

            }




            // BOTON ACTIVAR/DESACTIVAR
            if (columna == "Estado")
            {

                int id = Convert.ToInt32(
                dgvProveedores.Rows[e.RowIndex]
                .Cells["id_proveedor"].Value);



                bool activo = Convert.ToBoolean(
                dgvProveedores.Rows[e.RowIndex]
                .Cells["estado"].Value);



                if (activo)
                {

                    DialogResult r = MessageBox.Show(
                    "¿Desea desactivar este proveedor?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);



                    if (r == DialogResult.Yes)
                    {
                        CambiarEstado(id, false);
                    }

                }
                else
                {

                    DialogResult r = MessageBox.Show(
                    "¿Desea reactivar este proveedor?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);



                    if (r == DialogResult.Yes)
                    {
                        CambiarEstado(id, true);
                    }

                }

            }

        }

        private void CambiarEstado(int id, bool estado)
        {

            using (SqlConnection cn = new SqlConnection(conexion))
            {

                cn.Open();


                string query =
                @"UPDATE Proveedor
          SET estado=@estado
          WHERE id_proveedor=@id";


                SqlCommand cmd = new SqlCommand(query, cn);


                cmd.Parameters.AddWithValue("@estado", estado);

                cmd.Parameters.AddWithValue("@id", id);


                cmd.ExecuteNonQuery();

            }


            CargarProveedores();

        }

        private void btnNew_Click(object sender, EventArgs e)
        {

        }
    }//aqui es del form
}
