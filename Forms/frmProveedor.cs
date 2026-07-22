using FloristeriaBridget.Classes;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace FloristeriaBridget.Forms
{
    public partial class frmProveedor : Form
    {
        private readonly string _conexion =
            "Server=localhost;Database=floristeria2;Trusted_Connection=True;";

        private static readonly Color ColorEditar = Color.FromArgb(183, 110, 172); // morado
        private static readonly Color ColorDesactivar = Color.FromArgb(210, 60, 60);  // rojo
        private static readonly Color ColorReactivar = Color.FromArgb(80, 160, 80);  // verde
        private static readonly Color ColorEditarOff = Color.FromArgb(180, 180, 180); // gris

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
                foreach (string col in new[] { "colEditar", "colEstado" })
                    if (dgvProveedores.Columns.Contains(col))
                        dgvProveedores.Columns.Remove(col);

                using (SqlConnection cn = new SqlConnection(_conexion))
                {
                    cn.Open();

                    string consulta = @"
                        SELECT
                            id_proveedor,
                            nombre_proveedor,
                            telefono_proveedor,
                            correo_proveedor,
                            direccion_proveedor,
                            productos,
                            observaciones,
                            estado
                        FROM Proveedor";

                    SqlDataAdapter da = new SqlDataAdapter(consulta, cn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvProveedores.DataSource = dt;
                }

                if (dgvProveedores.Columns.Contains("id_proveedor"))
                    dgvProveedores.Columns["id_proveedor"].Visible = false;

                if (dgvProveedores.Columns.Contains("estado"))
                    dgvProveedores.Columns["estado"].Visible = false;
                SetHeader("nombre_proveedor", "Nombre");
                SetHeader("telefono_proveedor", "Teléfono");
                SetHeader("correo_proveedor", "Correo");
                SetHeader("direccion_proveedor", "Dirección");
                SetHeader("productos", "Productos");
                SetHeader("observaciones", "Observaciones");

                AgregarBotonesAccion();

                ActualizarBotonesEstado();

                dgvProveedores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar proveedores:\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetHeader(string col, string texto)
        {
            if (dgvProveedores.Columns.Contains(col))
                dgvProveedores.Columns[col].HeaderText = texto;
        }

        private void AgregarBotonesAccion()
        {
            DataGridViewButtonColumn colEditar = new DataGridViewButtonColumn();

            colEditar.Name = "colEditar";
            colEditar.HeaderText = "Editar";
            colEditar.Text = "Editar";
            colEditar.UseColumnTextForButtonValue = true;
            colEditar.FlatStyle = FlatStyle.Flat;
            colEditar.Width = 90;

            colEditar.DefaultCellStyle.BackColor = ColorEditar;
            colEditar.DefaultCellStyle.ForeColor = Color.White;
            colEditar.DefaultCellStyle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);

            dgvProveedores.Columns.Add(colEditar);
            DataGridViewButtonColumn colEstado = new DataGridViewButtonColumn();

            colEstado.Name = "colEstado";
            colEstado.HeaderText = "Estado";

            colEstado.UseColumnTextForButtonValue = false;

            colEstado.FlatStyle = FlatStyle.Flat;

            colEstado.Width = 110;

            colEstado.DefaultCellStyle.ForeColor = Color.White;
            colEstado.DefaultCellStyle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);

            dgvProveedores.Columns.Add(colEstado);
        }

        private void ActualizarBotonesEstado()
        {
            foreach (DataGridViewRow fila in dgvProveedores.Rows)
            {
                if (fila.IsNewRow)
                    continue;
                bool activo = Convert.ToBoolean(fila.Cells["estado"].Value);

                if (activo)
                {
                    fila.Cells["colEstado"].Value = "Desactivar";
                    fila.Cells["colEstado"].Style.BackColor = ColorDesactivar;
                }
                else
                {
                    fila.Cells["colEstado"].Value = "Reactivar";
                    fila.Cells["colEstado"].Style.BackColor = ColorReactivar;
                }

                fila.Cells["colEstado"].Style.ForeColor = Color.White;

                if (activo)
                {
                    fila.Cells["colEditar"].Style.BackColor = ColorEditar;
                }
                else
                {
                    fila.Cells["colEditar"].Style.BackColor = ColorEditarOff;
                }

                fila.Cells["colEditar"].Style.ForeColor = Color.White;
            }
        }

        private void dgvProveedores_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string colName = dgvProveedores.Columns[e.ColumnIndex].Name;

            DataTable dt = (DataTable)dgvProveedores.DataSource;
            int id = Convert.ToInt32(dt.Rows[e.RowIndex]["id_proveedor"]);
            bool activo = Convert.ToBoolean(dt.Rows[e.RowIndex]["estado"]);

            if (colName == "colEditar")
            {
                if (!activo)
                {
                    MessageBox.Show(
                        "No puede editar un proveedor desactivado.\nReactívelo primero.",
                        "Proveedor inactivo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                FrmEditarProveedor frm = new FrmEditarProveedor(id);

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CargarProveedores();
                }
            }
            else if (colName == "colEstado")
            {
                string accion = activo ? "desactivar" : "reactivar";
                string mensaje = activo
                    ? "¿Desea desactivar este proveedor?"
                    : "¿Desea reactivar este proveedor?";

                DialogResult r = MessageBox.Show(
                    mensaje,
                    $"Confirmar {accion}",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (r == DialogResult.Yes)
                    CambiarEstado(id, !activo);
            }
        }

        private void CambiarEstado(int id, bool nuevoEstado)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(_conexion))
                {
                    cn.Open();

                    string query =
                        @"UPDATE Proveedor
                          SET estado = @estado
                          WHERE id_proveedor = @id";

                    SqlCommand cmd = new SqlCommand(query, cn);
                    cmd.Parameters.AddWithValue("@estado", nuevoEstado);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                string resultado = nuevoEstado ? "reactivado" : "desactivado";
                MessageBox.Show($"Proveedor {resultado} correctamente.", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarProveedores();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cambiar estado:\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            nuevoProvedor novo = new nuevoProvedor();
            novo.Show();
            this.Hide();
            CargarProveedores(); 
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmMprov menu = new frmMprov();
            menu.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e) { }
    }
}