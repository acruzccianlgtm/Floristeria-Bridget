using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using FloristeriaBridget.Classes;

namespace FloristeriaBridget.Forms
{
   
    public partial class FrmInventario : Form
    {
        private readonly ProductoDAL _dal = new ProductoDAL();

        private DataTable _tablaCompleta;
        private DataTable _tablaFiltrada;
        private int       _paginaActual = 0;
        private const int FilasPorPagina = 8;

        private static readonly Color ColorEditar     = Color.FromArgb(183, 110, 172);
        private static readonly Color ColorDesactivar = Color.FromArgb(220, 70,  70);
        private static readonly Color ColorReactivar  = Color.FromArgb(100, 160, 100);
        private static readonly Color ColorEditarOff  = Color.FromArgb(180, 180, 180);

        public FrmInventario()
        {
            InitializeComponent();         
            this.Load += FrmInventario_Load;
        }

        private void FrmInventario_Load(object sender, EventArgs e)
        {
            CargarCategorias();
            CargarInventario();
            EstilizarGrilla();
        }

        private void CargarCategorias()
        {
            DataTable dt = _dal.ObtenerCategorias();

            DataRow fila = dt.NewRow();
            fila["id_categoria"]  = 0;
            fila["categoria_nom"] = "Todos";
            dt.Rows.InsertAt(fila, 0);

            cmbCategoria.DataSource    = dt;
            cmbCategoria.DisplayMember = "categoria_nom";
            cmbCategoria.ValueMember   = "id_categoria";
            cmbCategoria.SelectedIndex = 0;
        }

        private void CargarInventario()
        {
            _tablaCompleta = _dal.ObtenerTodos();
            _tablaFiltrada = _tablaCompleta;
            _paginaActual  = 0;
            MostrarPagina();
        }

        private void MostrarPagina()
        {
            if (_tablaFiltrada == null || _tablaFiltrada.Rows.Count == 0)
            {
                dgvInventario.DataSource = null;
                return;
            }

            int inicio   = _paginaActual * FilasPorPagina;
            int totalFil = _tablaFiltrada.Rows.Count;
            int fin      = Math.Min(inicio + FilasPorPagina, totalFil);

            foreach (string col in new[] { "colEditar", "colDesactivar" })
                if (dgvInventario.Columns.Contains(col))
                    dgvInventario.Columns.Remove(col);

            DataTable pagina = _tablaFiltrada.Clone();
            for (int i = inicio; i < fin; i++)
                pagina.ImportRow(_tablaFiltrada.Rows[i]);

            dgvInventario.DataSource = pagina;
            ConfigurarColumnas();

            btnAtras.Enabled     = _paginaActual > 0;
            btnSiguiente.Enabled = fin < totalFil;
        }

        private void ConfigurarColumnas()
        {
            if (dgvInventario.Columns.Count == 0) return;

            foreach (string col in new[] { "id_producto", "id_categoria", "cantidad", "activo" })
                if (dgvInventario.Columns.Contains(col))
                    dgvInventario.Columns[col].Visible = false;

            SetHeader("nombre_producto", "Producto");
            SetHeader("categoria",       "Categoría");
            SetHeader("stock",           "Stock");
            SetHeader("precio_unitario", "Precio (L.)");
            SetHeader("precio_histo",    "Precio Histórico (L.)");  
            SetHeader("proveedor",       "Proveedor");
            SetHeader("fecha_ingreso",   "Fecha Ingreso");

            foreach (string col in new[] { "precio_unitario", "precio_histo" })
                if (dgvInventario.Columns.Contains(col))
                    dgvInventario.Columns[col].DefaultCellStyle.Format = "N2";

            
            foreach (string col in new[] { "stock", "precio_unitario", "precio_histo" })
                if (dgvInventario.Columns.Contains(col))
                    dgvInventario.Columns[col].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;

            AgregarColumnaAcciones();
        }

        private void SetHeader(string nombre, string encabezado)
        {
            if (dgvInventario.Columns.Contains(nombre))
                dgvInventario.Columns[nombre].HeaderText = encabezado;
        }

        private void AgregarColumnaAcciones()
        {
            if (dgvInventario.Columns.Contains("colEditar")) return;

            var colEditar = new DataGridViewButtonColumn
            {
                Name       = "colEditar",
                HeaderText = "Acciones",
                Text       = " Editar",
                UseColumnTextForButtonValue = true,
                FlatStyle  = FlatStyle.Flat,
                Width      = 80
            };
            colEditar.DefaultCellStyle.BackColor = ColorEditar;
            colEditar.DefaultCellStyle.ForeColor = Color.White;
            colEditar.DefaultCellStyle.Font      = new Font("Segoe UI", 8.5F, FontStyle.Bold);

            var colDesactivar = new DataGridViewButtonColumn
            {
                Name       = "colDesactivar",
                HeaderText = "Acciones",
                Text       = " Desactivar",
                UseColumnTextForButtonValue = false,
                FlatStyle  = FlatStyle.Flat,
                Width      = 90
            };
            colDesactivar.DefaultCellStyle.BackColor = ColorDesactivar;
            colDesactivar.DefaultCellStyle.ForeColor = Color.White;
            colDesactivar.DefaultCellStyle.Font      = new Font("Segoe UI", 8.5F, FontStyle.Bold);

            dgvInventario.Columns.Add(colEditar);
            dgvInventario.Columns.Add(colDesactivar);

            int total = dgvInventario.Columns.Count;
            dgvInventario.Columns["colEditar"].DisplayIndex     = total - 2;
            dgvInventario.Columns["colDesactivar"].DisplayIndex = total - 1;
        }

        private void dgvInventario_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataTable dt = dgvInventario.DataSource as DataTable;
            if (dt == null || !dt.Columns.Contains("activo")) return;

            bool activo = Convert.ToBoolean(dt.Rows[e.RowIndex]["activo"]);
            string colName = dgvInventario.Columns[e.ColumnIndex].Name;

            
            var rowStyle = dgvInventario.Rows[e.RowIndex].DefaultCellStyle;
            if (!activo)
            {
                rowStyle.BackColor = Color.FromArgb(230, 230, 230);
                rowStyle.ForeColor = Color.Gray;
            }
            else
            {
                rowStyle.BackColor = Color.White;
                rowStyle.ForeColor = Color.Black;
            }

            if (colName == "colDesactivar")
            {
                e.Value = activo ? " Desactivar" : " Reactivar";
                e.CellStyle.BackColor = activo ? ColorDesactivar : ColorReactivar;
                e.FormattingApplied   = true;
            }

            if (colName == "colEditar")
            {
                e.CellStyle.BackColor = activo ? ColorEditar : ColorEditarOff;
                e.FormattingApplied   = true;
            }
        }

        private void dgvInventario_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int  idProducto = ObtenerIdProductoFila(e.RowIndex);
            bool activo     = ObtenerActivoFila(e.RowIndex);
            string colName  = dgvInventario.Columns[e.ColumnIndex].Name;

            if (colName == "colEditar")
            {
                if (!activo)
                {
                    MessageBox.Show(
                        "No se puede editar un producto desactivado.\nReactívalo primero.",
                        "Producto inactivo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                AbrirFormularioEdicion(idProducto);
            }
            else if (colName == "colDesactivar")
            {
                ToggleActivarDesactivar(idProducto, activo);
            }
        }

        private int ObtenerIdProductoFila(int rowIndex)
        {
            DataTable dt = (DataTable)dgvInventario.DataSource;
            return Convert.ToInt32(dt.Rows[rowIndex]["id_producto"]);
        }

        private bool ObtenerActivoFila(int rowIndex)
        {
            DataTable dt = (DataTable)dgvInventario.DataSource;
            if (dt == null || !dt.Columns.Contains("activo")) return true;
            return Convert.ToBoolean(dt.Rows[rowIndex]["activo"]);
        }

        private void ToggleActivarDesactivar(int idProducto, bool estadoActual)
        {
            string accion  = estadoActual ? "desactivar" : "reactivar";
            string mensaje = estadoActual
                ? "¿Desea desactivar este producto?\nNo aparecerá en el inventario hasta reactivarlo."
                : "¿Desea reactivar este producto?";

            if (MessageBox.Show(mensaje, $"Confirmar {accion}",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            bool exito = _dal.CambiarEstado(idProducto, !estadoActual);
            if (exito)
            {
                string resultado = !estadoActual ? "reactivado" : "desactivado";
                MessageBox.Show($"Producto {resultado} correctamente.", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarInventario();
            }
            else
                MessageBox.Show("No se pudo cambiar el estado del producto.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void AbrirFormularioEdicion(int idProducto)
        {
            DataTable dt = _dal.ObtenerPorId(idProducto);
            if (dt.Rows.Count == 0) return;

            DataRow fila = dt.Rows[0];
            Producto p = new Producto
            {
                IdProducto      = Convert.ToInt32(fila["id_producto"]),
                NombreProducto  = fila["nombre_producto"].ToString(),
                IdCategoria     = Convert.ToInt32(fila["id_categoria"]),
                Stock           = Convert.ToInt32(fila["stock"]),
                PrecioUnitario  = Convert.ToDecimal(fila["precio_unitario"]),
                PrecioHistorico = Convert.ToDecimal(fila["precio_histo"]),
                FechaIngreso    = Convert.ToDateTime(fila["fecha_ingreso"]),
                Cantidad        = Convert.ToInt32(fila["cantidad"]),
                IdProveedor     = dt.Columns.Contains("id_proveedor")
                                    ? Convert.ToInt32(fila["id_proveedor"]) : 0
            };

            using (FrmProducto frm = new FrmProducto(p, _dal))
                if (frm.ShowDialog() == DialogResult.OK)
                    CargarInventario();
        }

      
        private void btnAgregarProd_Click(object sender, EventArgs e)
        {
            using (FrmProducto frm = new FrmProducto(null, _dal))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CargarInventario();
                }
            }
        }

       
        private void txtBuscar_TextChanged(object sender, EventArgs e)          => AplicarFiltros();
        private void cmbCategoria_SelectedIndexChanged(object sender, EventArgs e) => AplicarFiltros();

        private void AplicarFiltros()
        {
            if (_tablaCompleta == null) return;

            string texto = txtBuscar.Text.Trim().ToLower();
            int    idCat = Convert.ToInt32(cmbCategoria.SelectedValue ?? 0);

            DataView vista = _tablaCompleta.DefaultView;
            string filtro  = "";

            if (!string.IsNullOrEmpty(texto))
                filtro += $"(nombre_producto LIKE '%{texto}%' OR proveedor LIKE '%{texto}%')";

            if (idCat > 0)
            {
                if (filtro != "") filtro += " AND ";
                filtro += $"id_categoria = {idCat}";
            }

            vista.RowFilter = filtro;
            _tablaFiltrada  = vista.ToTable();
            _paginaActual   = 0;
            MostrarPagina();
        }

    
        private void EstilizarGrilla()
        {
            dgvInventario.GridColor       = Color.FromArgb(220, 200, 220);
            dgvInventario.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvInventario.CellFormatting += dgvInventario_CellFormatting;
        }

       
        private void btnMenuPrincipal_Click(object sender, EventArgs e)
        {
            frmMenu menu = new frmMenu();
            menu.Show();
            this.Hide();
        }

      
        private void btnAtras_Click(object sender, EventArgs e)
        {
            if (_paginaActual > 0) { _paginaActual--; MostrarPagina(); }
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            int total = (int)Math.Ceiling((double)_tablaFiltrada.Rows.Count / FilasPorPagina);
            if (_paginaActual < total - 1) { _paginaActual++; MostrarPagina(); }
        }

     
        private void btnImprimir_Click(object sender, EventArgs e)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += ImprimirPagina;
            new PrintPreviewDialog { Document = pd, Width = 900, Height = 700 }.ShowDialog();
        }

        private void ImprimirPagina(object sender, PrintPageEventArgs e)
        {
            Graphics g       = e.Graphics;
            Font fT          = new Font("Segoe UI", 14, FontStyle.Bold);
            Font fH          = new Font("Segoe UI", 9,  FontStyle.Bold);
            Font fC          = new Font("Segoe UI", 8);
            Brush bPurple    = new SolidBrush(Color.FromArgb(183, 110, 172));

            int x = 30, y = 30;
            g.DrawString("Floristería Bridget — Reporte de Inventario", fT, bPurple, x, y);
            y += 40;

            string[] cols   = { "Producto", "Categoría", "Stock", "Precio (L.)", "P. Hist. (L.)", "Proveedor", "Fecha" };
            int[]    anchos = { 115, 70, 45, 72, 78, 105, 75 };
            int totalAncho  = 0; foreach (int a in anchos) totalAncho += a;

            g.FillRectangle(bPurple, x, y, totalAncho, 22);
            int cx = x;
            foreach (var (col, ancho) in System.Linq.Enumerable.Zip(cols, anchos, (a, b) => (a, b)))
            { g.DrawString(col, fH, Brushes.White, cx + 2, y + 4); cx += ancho; }
            y += 22;

            if (_tablaFiltrada != null)
                foreach (DataRow fila in _tablaFiltrada.Rows)
                {
                    cx = x;
                    string[] vals = {
                        fila["nombre_producto"].ToString(),
                        fila["categoria"].ToString(),
                        fila["stock"].ToString(),
                        Convert.ToDecimal(fila["precio_unitario"]).ToString("N2"),
                        Convert.ToDecimal(fila["precio_histo"]).ToString("N2"),
                        fila["proveedor"].ToString(),
                        Convert.ToDateTime(fila["fecha_ingreso"]).ToString("d/MM/yyyy")
                    };
                    foreach (var (v, a) in System.Linq.Enumerable.Zip(vals, anchos, (a, b) => (a, b)))
                    { g.DrawString(v, fC, Brushes.Black, cx + 2, y + 3); cx += a; }
                    y += 20;
                    if (y > e.PageBounds.Height - 40) break;
                }
        }

        
        private void btnDescargarPDF_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter   = "Archivo PDF (*.pdf)|*.pdf";
                sfd.FileName = $"Inventario_{DateTime.Now:yyyyMMdd_HHmm}.pdf";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    using (iTextSharp.text.Document doc = new iTextSharp.text.Document())
                    {
                        iTextSharp.text.pdf.PdfWriter.GetInstance(
                            doc, new System.IO.FileStream(sfd.FileName, System.IO.FileMode.Create));
                        doc.Open();

                        var fuente = iTextSharp.text.FontFactory.GetFont("Arial", 14,
                            iTextSharp.text.Font.BOLD,
                            new iTextSharp.text.BaseColor(183, 110, 172));
                        doc.Add(new iTextSharp.text.Paragraph(
                            "Floristería Bridget — Reporte de Inventario", fuente));
                        doc.Add(new iTextSharp.text.Paragraph(" "));

                        iTextSharp.text.pdf.PdfPTable tabla =
                            new iTextSharp.text.pdf.PdfPTable(7);
                        tabla.WidthPercentage = 100;

                        foreach (string enc in new[] {
                            "Producto","Categoría","Stock",
                            "Precio (L.)","P. Histórico (L.)","Proveedor","Fecha Ingreso" })
                        {
                            var cell = new iTextSharp.text.pdf.PdfPCell(
                                new iTextSharp.text.Phrase(enc));
                            cell.BackgroundColor     = new iTextSharp.text.BaseColor(183, 110, 172);
                            cell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                            tabla.AddCell(cell);
                        }

                        if (_tablaFiltrada != null)
                            foreach (DataRow fila in _tablaFiltrada.Rows)
                            {
                                tabla.AddCell(fila["nombre_producto"].ToString());
                                tabla.AddCell(fila["categoria"].ToString());
                                tabla.AddCell(fila["stock"].ToString());
                                tabla.AddCell(Convert.ToDecimal(fila["precio_unitario"]).ToString("N2"));
                                tabla.AddCell(Convert.ToDecimal(fila["precio_histo"]).ToString("N2"));
                                tabla.AddCell(fila["proveedor"].ToString());
                                tabla.AddCell(Convert.ToDateTime(fila["fecha_ingreso"]).ToString("d/MM/yyyy"));
                            }

                        doc.Add(tabla);
                        doc.Close();
                    }
                    MessageBox.Show("PDF generado exitosamente.", "Éxito",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al generar PDF:\n{ex.Message}", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

 
        private void FrmInventario_Load_1(object sender, EventArgs e)
        {

        }

        private void FrmInventario_Load_2(object sender, EventArgs e)
        {

        }
    }
}
