using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using FloristeriaBridget.Classes;

namespace FloristeriaBridget.Forms
{
    public partial class frmRpedido : Form
    {
        private DatosOrdenCompra _ordenActual;
        public string EstadoSeleccionado { get; private set; } = "Pendiente";

        public frmRpedido(DatosOrdenCompra orden)
        {
            InitializeComponent();
            this._ordenActual = orden;

            ConfigurarComboBoxEstado();
            CargarProductosEnGrilla();
        }

        private void ConfigurarComboBoxEstado()
        {
            cmbstate.Items.Clear();
            cmbstate.Items.AddRange(new object[] { "Completado", "Parcial" });
            cmbstate.SelectedIndex = 0; 
        }

        private void CargarProductosEnGrilla()
        {
            if (_ordenActual == null || _ordenActual.Productos == null) return;

            DataTable dt = new DataTable();
            dt.Columns.Add("Producto", typeof(string));
            dt.Columns.Add("Cantidad a Ingresar", typeof(int));

            foreach (var prod in _ordenActual.Productos)
            {
                dt.Rows.Add(prod.Nombre, prod.Cantidad);
            }

            dgvstate.DataSource = dt;
            dgvstate.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvstate.DefaultCellStyle.BackColor = Color.White;
            dgvstate.DefaultCellStyle.ForeColor = Color.Black;
            dgvstate.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 210, 230);
            dgvstate.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgvstate.EnableHeadersVisualStyles = false;
            dgvstate.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(160, 90, 170);
            dgvstate.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvstate.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

            dgvstate.GridColor = Color.LightGray;
            dgvstate.CellBorderStyle = DataGridViewCellBorderStyle.Single;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cmbstate.SelectedItem == null)
            {
                MessageBox.Show("Por favor seleccione un estado para el pedido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            EstadoSeleccionado = cmbstate.SelectedItem.ToString();
            string connStr = "Server=localhost;Database=floristeria2;Trusted_Connection=True;";

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();

                    foreach (var prod in _ordenActual.Productos)
                    {
                        string sql = @"UPDATE Producto 
                                       SET stock = ISNULL(stock, 0) + @cantidad,
                                           cantidad = ISNULL(cantidad, 0) + @cantidad
                                       WHERE id_producto = @idProd";

                        using (SqlCommand cmd = new SqlCommand(sql, con))
                        {
                            cmd.Parameters.AddWithValue("@cantidad", prod.Cantidad);
                            cmd.Parameters.AddWithValue("@idProd", prod.IdProducto);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("¡Pedido registrado con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

//                this.DialogResult = DialogResult.OK;
                frmOrdenCompra orden = new frmOrdenCompra();
                orden.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar el inventario:\n{ex.Message}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnno_Click(object sender, EventArgs e)
        {
            frmOrdenCompra orden = new frmOrdenCompra();
            orden.Show();
            this.Hide();
        }
    }
}