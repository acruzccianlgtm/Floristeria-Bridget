using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

using System.Windows.Forms;

namespace FloristeriaBridget.Forms
{
    public partial class frmClientes : Form
    {
        private readonly string conexion =
        "Server=localhost;Database=floristeria2;Trusted_Connection=True;";
        public frmClientes()
        {
            InitializeComponent();
        }

        private void btnmenu_Click(object sender, EventArgs e)
        {
            frmMenu menu = new frmMenu();
            menu.Show();
            this.Close();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            frmAgregarC add = new frmAgregarC();
            add.Show();
            this.Close();
        }
        private void CargarClientes()
        {
            try
            {
                if (dgvClientes.Columns.Contains("colEditar"))
                    dgvClientes.Columns.Remove("colEditar");

                if (dgvClientes.Columns.Contains("colEstado"))
                    dgvClientes.Columns.Remove("colEstado");

                using (SqlConnection cn = new SqlConnection(conexion))
                {
                    cn.Open();

                    string sql = @"SELECT
                            id_cliente,
                            nombre,
                            correo,
                            telefono,
                            servicio_solicitado,
                            direccion,
                            activo
                           FROM Cliente";

                    SqlDataAdapter da = new SqlDataAdapter(sql, cn);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvClientes.DataSource = dt;
                }

               // dgvClientes.Columns["id_cliente"].Visible = false;
                dgvClientes.Columns["activo"].Visible = false;

                dgvClientes.Columns["id_cliente"].HeaderText = "Identidad";
                dgvClientes.Columns["nombre"].HeaderText = "Nombre";
                dgvClientes.Columns["correo"].HeaderText = "Correo";
                dgvClientes.Columns["telefono"].HeaderText = "Teléfono";
                dgvClientes.Columns["servicio_solicitado"].HeaderText = "Servicio";
                dgvClientes.Columns["direccion"].HeaderText = "Dirección";

                AgregarBotones();

                ActualizarBotones();

                dgvClientes.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void AgregarBotones()
        {
            DataGridViewButtonColumn editar =
                new DataGridViewButtonColumn();

            editar.Name = "colEditar";
            editar.HeaderText = "Editar";
            editar.Text = "Editar";
            editar.UseColumnTextForButtonValue = true;

            dgvClientes.Columns.Add(editar);

            DataGridViewButtonColumn estado =
                new DataGridViewButtonColumn();

            estado.Name = "colEstado";
            estado.HeaderText = "Estado";

            estado.UseColumnTextForButtonValue = false;

            dgvClientes.Columns.Add(estado);
        }
        private void ActualizarBotones()
        {
            foreach (DataGridViewRow fila in dgvClientes.Rows)
            {
                if (fila.IsNewRow)
                    continue;

                bool activo =
                    Convert.ToBoolean(fila.Cells["activo"].Value);

                if (activo)
                {
                    fila.Cells["colEstado"].Value = "Desactivar";

                    fila.Cells["colEstado"].Style.BackColor = Color.Red;

                    fila.Cells["colEditar"].Style.BackColor =
                        Color.MediumPurple;
                }
                else
                {
                    fila.Cells["colEstado"].Value = "Reactivar";

                    fila.Cells["colEstado"].Style.BackColor = Color.Green;

                    fila.Cells["colEditar"].Style.BackColor =
                        Color.Gray;
                }

                fila.Cells["colEstado"].Style.ForeColor = Color.White;
                fila.Cells["colEditar"].Style.ForeColor = Color.White;
            }
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            string columna = dgvClientes.Columns[e.ColumnIndex].Name;

            long id = Convert.ToInt64(
            dgvClientes.Rows[e.RowIndex].Cells["id_cliente"].Value);

            bool activo = Convert.ToBoolean(
                dgvClientes.Rows[e.RowIndex].Cells["activo"].Value);

            if (columna == "colEditar")
            {
                if (!activo)
                {
                    MessageBox.Show("No puede editar un cliente desactivado.");
                    return;
                }

                frmeditarC frm = new frmeditarC(id);

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CargarClientes();
                }
            }

            // ACTIVAR / DESACTIVAR
            if (columna == "colEstado")
            {
                DialogResult r = MessageBox.Show(
                    activo
                    ? "¿Desea desactivar este cliente?"
                    : "¿Desea reactivar este cliente?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (r == DialogResult.Yes)
                {
                    CambiarEstado(id, !activo);
                }
            }
        }

        private void CambiarEstado(long id, bool estado)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                string sql =
                @"UPDATE Cliente
          SET activo=@activo
          WHERE id_cliente=@id";

                SqlCommand cmd = new SqlCommand(sql, cn);

                cmd.Parameters.AddWithValue("@activo", estado);

                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }

            CargarClientes();
        }

        private void frmClientes_Load(object sender, EventArgs e)
        {
            CargarClientes();
        }
    }
}
