using FloristeriaBridget.Classes;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace FloristeriaBridget.Forms
{
    public partial class frmOrdenCompra : Form
    {
        private readonly OrdenCompraDAL _dal = new OrdenCompraDAL();

        private static readonly Color ColorImprimir = Color.FromArgb(217, 130, 43);
        private static readonly Color ColorEliminar = Color.FromArgb(210, 60, 60);
        private static readonly Color ColorPedido = Color.FromArgb(70, 160, 70);

        public frmOrdenCompra()
        {
            InitializeComponent();

            // Vinculamos el evento CellFormatting por código para asegurar su funcionamiento
            dgvOrdenes.CellFormatting += dgvOrdenes_CellFormatting;
        }

        private void frmOrdenCompra_Load(object sender, EventArgs e)
        {
            CargarOrdenes();
        }

        private void CargarOrdenes()
        {
            try
            {
                // 1. Limpiamos las columnas dinámicas previas para evitar duplicados
                if (dgvOrdenes.Columns.Contains("colRegistrar")) dgvOrdenes.Columns.Remove("colRegistrar");
                if (dgvOrdenes.Columns.Contains("colImprimir")) dgvOrdenes.Columns.Remove("colImprimir");
                if (dgvOrdenes.Columns.Contains("colEliminar")) dgvOrdenes.Columns.Remove("colEliminar");

                // 2. Obtener datos desde la DAL
                DataTable dt = string.IsNullOrWhiteSpace(txtBuscar.Text)
                    ? _dal.ObtenerListado()
                    : _dal.BuscarPorTexto(txtBuscar.Text.Trim());

                // 3. Crear la columna virtual 'Estado' en memoria si no viene en el DataTable
                if (!dt.Columns.Contains("Estado"))
                {
                    dt.Columns.Add("Estado", typeof(string));
                    foreach (DataRow fila in dt.Rows)
                    {
                        fila["Estado"] = "Pendiente";
                    }
                }

                // 4. Asignar el origen de datos
                dgvOrdenes.DataSource = dt;

                // 5. Ajustar textos de cabecera
                SetHeader("No", "No.");
                SetHeader("Fecha", "Fecha");
                SetHeader("Proveedor", "Proveedor");
                SetHeader("Producto", "Producto");
                SetHeader("Cantidad", "Cantidad");
                SetHeader("Total", "Total");
                SetHeader("Estado", "Estado");

                // 6. Agregar los botones
                AgregarBotonesAccion();

                dgvOrdenes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las órdenes de compra:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetHeader(string col, string texto)
        {
            if (dgvOrdenes.Columns.Contains(col))
                dgvOrdenes.Columns[col].HeaderText = texto;
        }

        private void AgregarBotonesAccion()
        {
            var colRegistrar = new DataGridViewButtonColumn
            {
                Name = "colRegistrar",
                HeaderText = "Acción",
                Text = "Registrar",
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat,
                Width = 90
            };
            colRegistrar.DefaultCellStyle.BackColor = ColorPedido;
            colRegistrar.DefaultCellStyle.ForeColor = Color.White;
            colRegistrar.DefaultCellStyle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            dgvOrdenes.Columns.Add(colRegistrar);

            var colImprimir = new DataGridViewButtonColumn
            {
                Name = "colImprimir",
                HeaderText = "",
                Text = "🖨",
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat,
                Width = 50
            };
            colImprimir.DefaultCellStyle.BackColor = ColorImprimir;
            colImprimir.DefaultCellStyle.ForeColor = Color.White;
            colImprimir.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvOrdenes.Columns.Add(colImprimir);

            var colEliminar = new DataGridViewButtonColumn
            {
                Name = "colEliminar",
                HeaderText = "",
                Text = "🗑",
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat,
                Width = 50
            };
            colEliminar.DefaultCellStyle.BackColor = ColorEliminar;
            colEliminar.DefaultCellStyle.ForeColor = Color.White;
            colEliminar.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvOrdenes.Columns.Add(colEliminar);
        }

        private void dgvOrdenes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string colName = dgvOrdenes.Columns[e.ColumnIndex].Name;
            int idOrden = Convert.ToInt32(dgvOrdenes.Rows[e.RowIndex].Cells["No"].Value);

            if (colName == "colRegistrar")
            {
                string estadoActual = dgvOrdenes.Rows[e.RowIndex].Cells["Estado"].Value?.ToString();
                if (estadoActual == "Completado")
                {
                    MessageBox.Show("Esta orden ya ha sido recibida por completo y no se puede volver a registrar.",
                                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DatosOrdenCompra orden = _dal.ObtenerPorId(idOrden);
                if (orden == null)
                {
                    MessageBox.Show("No se pudieron recuperar los detalles de la orden.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                frmRpedido frmRecibir = new frmRpedido(orden);

                if (frmRecibir.ShowDialog(this) == DialogResult.OK)
                {
                    DataTable dt = (DataTable)dgvOrdenes.DataSource;

                    foreach (DataRow fila in dt.Rows)
                    {
                        if (Convert.ToInt32(fila["No"]) == idOrden)
                        {
                            fila["Estado"] = frmRecibir.EstadoSeleccionado;
                            break;
                        }
                    }

                    dgvOrdenes.DataSource = null;
                    dgvOrdenes.DataSource = dt;

                    SetHeader("No", "No.");
                    SetHeader("Fecha", "Fecha");
                    SetHeader("Proveedor", "Proveedor");
                    SetHeader("Producto", "Producto");
                    SetHeader("Cantidad", "Cantidad");
                    SetHeader("Total", "Total");
                    SetHeader("Estado", "Estado");

                    if (dgvOrdenes.Columns.Contains("colRegistrar")) dgvOrdenes.Columns.Remove("colRegistrar");
                    if (dgvOrdenes.Columns.Contains("colImprimir")) dgvOrdenes.Columns.Remove("colImprimir");
                    if (dgvOrdenes.Columns.Contains("colEliminar")) dgvOrdenes.Columns.Remove("colEliminar");
                    AgregarBotonesAccion();

                    dgvOrdenes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            else if (colName == "colImprimir")
            {
                var orden = _dal.ObtenerPorId(idOrden);
                if (orden == null)
                {
                    MessageBox.Show("No se encontró la orden.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                using (var frm = new FrmVistaOrdenCompra(orden))
                    frm.ShowDialog(this);
            }
            else if (colName == "colEliminar")
            {
                DialogResult r = MessageBox.Show(
                    $"¿Eliminar la orden de compra No. {idOrden:D4}? Esta acción no se puede deshacer.",
                    "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (r == DialogResult.Yes)
                {
                    try
                    {
                        _dal.Eliminar(idOrden);
                        CargarOrdenes();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("No se pudo eliminar la orden:\n" + ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            this.Hide();
        }

        private void dgvOrdenes_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvOrdenes.Columns[e.ColumnIndex].Name == "colRegistrar")
            {
                string estado = dgvOrdenes.Rows[e.RowIndex].Cells["Estado"].Value?.ToString();

                if (estado == "Completado")
                {
                    e.Value = "🔒 Recibido";
                    e.CellStyle.BackColor = Color.DarkGray;
                    e.CellStyle.ForeColor = Color.White;
                    e.CellStyle.SelectionBackColor = Color.DarkGray;
                    e.CellStyle.SelectionForeColor = Color.White;
                }
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarOrdenes();
        }

        private void btnNuevaOrden_Click(object sender, EventArgs e)
        {
            frmNuevaOrdenCompra nueva = new frmNuevaOrdenCompra();
            nueva.Show();
            CargarOrdenes();
            this.Hide();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            frmMenu menu = new frmMenu();
            menu.Show();
            this.Hide();
        }
    }
}