using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using FloristeriaBridget.Classes;

namespace FloristeriaBridget.Forms
{
    public partial class frmNuevaOrdenCompra : Form
    {
        private static readonly Color ColorFondo = Color.FromArgb(243, 230, 243);
        private static readonly Color ColorHeader = Color.FromArgb(193, 137, 196);
        private static readonly Color ColorPanel = Color.FromArgb(232, 249, 233); 

        private static readonly Color ColorAccent = Color.FromArgb(232, 62, 140);
        private static readonly Color ColorInput = Color.FromArgb(215, 180, 215);
        private static readonly Color ColorBoton = Color.FromArgb(122, 156, 77);
        private static readonly Color ColorBotonFg = Color.FromArgb(30, 45, 20);

        private readonly OrdenCompraDAL _dal = new OrdenCompraDAL();
        private readonly List<FilaProductoOC> _productos = new List<FilaProductoOC>();

        private ComboBox       cmbProveedor;
        private ComboBox       cmbResponsable;
        private DateTimePicker dtpFecha;
        private DateTimePicker dtpEntrega;
        private Panel          pnlFilas;
        private Label          lblNumero;

        private int _siguienteId;

        private const int Y_ENCAB   = 15;
        private const int Y_SEP     = 75;
        private const int Y_CAMPOS  = 88;
        private const int Y_CAMPOS2 = 158;
        private const int Y_PRODTIT = 232;
        private const int Y_COLHEAD = 262;
        private const int Y_FILAS   = 282;
        private const int FILA_H    = 38;
        private const int MAX_FILAS = 5;
        private const int Y_BOTONES = 500;
        private const int PANEL_H   = 560;

        public frmNuevaOrdenCompra()
        {
            InitializeComponent();
            ConfigurarForm();
            ConstruirUI();
            CargarCombos();
            AgregarFila();
        }

        private void ConfigurarForm()
        {
            Text            = "Floristería Bridget – Nueva Orden de Compra";
            Size            = new Size(960, 700);
            MinimumSize     = new Size(960, 700);
            StartPosition   = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox     = false;
            BackColor       = ColorFondo;
            DoubleBuffered  = true;
        }

        private void ConstruirUI()
        {
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = ColorHeader };
            Controls.Add(pnlHeader);

            pnlHeader.Controls.Add(Lbl("🚚", new Font("Segoe UI Emoji", 20), Color.White, 18, 6));
            pnlHeader.Controls.Add(Lbl("Floristería Bridget", new Font("Segoe UI", 16, FontStyle.Bold), Color.White, 75, 4));
            pnlHeader.Controls.Add(Lbl("Nueva Orden de Compra", new Font("Segoe UI", 10), Color.FromArgb(235, 200, 220), 77, 36));

            var btnVolver = Btn("⬅  Volver al Menú", Color.FromArgb(248, 236, 248), ColorAccent, 150, 34); btnVolver.Location = new Point(790, 18);
            btnVolver.Click   += (s, e) => { new frmOrdenCompra().Show(); Close(); };
            pnlHeader.Controls.Add(btnVolver);

            var pnlCuerpo = new Panel
            {
                Location   = new Point(0, 70),
                Size       = new Size(960, 630),
                BackColor  = ColorFondo,
                AutoScroll = true
            };
            Controls.Add(pnlCuerpo);

            var pnlMain = new Panel
            {
                Location  = new Point(28, 18),
                Size      = new Size(896, PANEL_H),
                BackColor = ColorPanel
            };
            pnlMain.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = RP(((Panel)s).ClientRectangle, 16))
                    ((Panel)s).Region = new Region(path);
            };
            pnlCuerpo.Controls.Add(pnlMain);

            pnlMain.Controls.Add(Lbl("📄", new Font("Segoe UI Emoji", 18), ColorAccent, 20, Y_ENCAB));
            pnlMain.Controls.Add(Lbl("Crear Orden de Compra", new Font("Segoe UI", 14, FontStyle.Bold), Color.Black, 68, Y_ENCAB));
            pnlMain.Controls.Add(Lbl("Completa la información para generar la orden", new Font("Segoe UI", 9), Color.Black, 68, Y_ENCAB + 24));

            lblNumero = Lbl("No. -----", new Font("Segoe UI", 12, FontStyle.Bold), ColorAccent, 760, Y_ENCAB + 6);
            pnlMain.Controls.Add(lblNumero);

            pnlMain.Controls.Add(new Label
            {
                BorderStyle = BorderStyle.Fixed3D,
                Size        = new Size(856, 2),
                Location    = new Point(20, Y_SEP),
                BackColor   = Color.FromArgb(90, 70, 80)
            });

            pnlMain.Controls.Add(Lbl("Proveedor *", new Font("Segoe UI", 10), ColorAccent, 20, Y_CAMPOS));
            cmbProveedor = ComboEstilo(20, Y_CAMPOS + 22, 400);
            cmbProveedor.SelectedIndexChanged += (s, e) => CargarProductosDelProveedor();
            pnlMain.Controls.Add(cmbProveedor);

            pnlMain.Controls.Add(Lbl("Responsable *", new Font("Segoe UI", 10), ColorAccent, 460, Y_CAMPOS));
            cmbResponsable = ComboEstilo(460, Y_CAMPOS + 22, 396);
            pnlMain.Controls.Add(cmbResponsable);

            pnlMain.Controls.Add(Lbl("Fecha *", new Font("Segoe UI", 10), ColorAccent, 20, Y_CAMPOS2));
            dtpFecha = new DateTimePicker
            {
                Location = new Point(20, Y_CAMPOS2 + 22),
                Size     = new Size(400, 32),
                Font     = new Font("Segoe UI", 10),
                Format   = DateTimePickerFormat.Short,
                Value    = DateTime.Today
            };
            pnlMain.Controls.Add(dtpFecha);

            pnlMain.Controls.Add(Lbl("Fecha de Entrega *", new Font("Segoe UI", 10), ColorAccent, 460, Y_CAMPOS2));
            dtpEntrega = new DateTimePicker
            {
                Location = new Point(460, Y_CAMPOS2 + 22),
                Size     = new Size(396, 32),
                Font     = new Font("Segoe UI", 10),
                Format   = DateTimePickerFormat.Short,
                Value    = DateTime.Today.AddDays(2)
            };
            pnlMain.Controls.Add(dtpEntrega);

            pnlMain.Controls.Add(Lbl("Productos Solicitados *", new Font("Segoe UI", 13, FontStyle.Bold), ColorAccent, 20, Y_PRODTIT));

            var btnAgregar = Btn("➕  Agregar Productos", ColorBoton, ColorBotonFg, 190, 30);
            btnAgregar.Location = new Point(686, Y_PRODTIT - 2);
            btnAgregar.Click   += (s, e) => AgregarFila();
            pnlMain.Controls.Add(btnAgregar);

            pnlMain.Controls.Add(Lbl("Productos", new Font("Segoe UI", 9, FontStyle.Bold), ColorAccent, 20, Y_COLHEAD));
            pnlMain.Controls.Add(Lbl("Cantidad",  new Font("Segoe UI", 9, FontStyle.Bold), ColorAccent, 380, Y_COLHEAD));
            pnlMain.Controls.Add(Lbl("Unidad",    new Font("Segoe UI", 9, FontStyle.Bold), ColorAccent, 560, Y_COLHEAD));

            pnlFilas = new Panel
            {
                Location   = new Point(20, Y_FILAS),
                Size       = new Size(856, MAX_FILAS * FILA_H),
                BackColor  = Color.Transparent,
                AutoScroll = false
            };
            pnlMain.Controls.Add(pnlFilas);

            var btnGen = Btn("Generar Orden", ColorBoton, ColorBotonFg, 150, 38);
            btnGen.Location = new Point(280, Y_BOTONES);
            btnGen.Click   += BtnGenerar_Click;
            pnlMain.Controls.Add(btnGen);

            var btnImp = Btn("Imprimir", ColorBoton, ColorBotonFg, 120, 38);
            btnImp.Location = new Point(444, Y_BOTONES);
            btnImp.Click   += BtnImprimir_Click;
            pnlMain.Controls.Add(btnImp);

            var btnLim = Btn("Limpiar", ColorBoton, ColorBotonFg, 120, 38);
            btnLim.Location = new Point(578, Y_BOTONES);
            btnLim.Click   += (s, e) => Limpiar();
            pnlMain.Controls.Add(btnLim);
        }

        private ComboBox ComboEstilo(int x, int y, int w) => new ComboBox
        {
            Location      = new Point(x, y),
            Size          = new Size(w, 32),
            Font          = new Font("Segoe UI", 10),
            DropDownStyle = ComboBoxStyle.DropDownList,
            BackColor     = ColorInput,
            ForeColor     = Color.White,
            FlatStyle     = FlatStyle.Flat,
            //ForeColor = Color.FromArgb(40, 40, 40)
        };

        private void CargarCombos()
        {
            try
            {
                DataTable dtProv = _dal.ObtenerProveedores();
                cmbProveedor.DisplayMember = "nombre_proveedor";
                cmbProveedor.ValueMember   = "id_proveedor";
                cmbProveedor.DataSource    = dtProv;

                DataTable dtResp = _dal.ObtenerResponsables();
                cmbResponsable.DisplayMember = "nombre_completo";
                cmbResponsable.ValueMember   = "id_empleado";
                cmbResponsable.DataSource    = dtResp;

                _siguienteId = _dal.ObtenerSiguienteId();
                lblNumero.Text = $"No. {_siguienteId:D4}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudieron cargar los datos:\n{ex.Message}",
                    "BD", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private DataTable _productosDisponibles;

        private void CargarProductosDelProveedor()
        {
            if (cmbProveedor.SelectedValue == null) return;
            int idProv = Convert.ToInt32(cmbProveedor.SelectedValue);
            _productosDisponibles = _dal.ObtenerProductosPorProveedor(idProv);

            foreach (Control fila in pnlFilas.Controls)
            {
                foreach (Control control in fila.Controls)
                {
                    if (control is ComboBox cb &&
                        cb.Name == "cmbProducto")
                    {
                        AsignarProductos(cb);
                    }
                }
            }
        }

        private void AsignarProductos(ComboBox cmbProd)
        {
            if (_productosDisponibles == null || _productosDisponibles.Rows.Count == 0) return;
            cmbProd.DisplayMember = "nombre_producto";
            cmbProd.ValueMember   = "id_producto";
            cmbProd.DataSource    = _productosDisponibles.Copy();
        }

        private void AgregarFila()
        {
            if (_productos.Count >= 12)
            {
                MessageBox.Show("Máximo 12 productos por orden.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int idx = _productos.Count;
            var fila = new FilaProductoOC();
            _productos.Add(fila);

            var pnlFila = new Panel
            {
                Location  = new Point(0, idx * FILA_H),
                Size      = new Size(856, FILA_H - 2),
                BackColor = Color.Transparent,
                Tag       = idx
            };

            var cmbProd = new ComboBox
            {
                Location = new Point(0, 2),
                Size = new Size(360, 30),
                Font = new Font("Segoe UI", 9),
                BackColor = ColorInput,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Tag = idx,
                Name = "cmbProducto"
            };

            cmbProd.Name = "cmbProducto";

            AsignarProductos(cmbProd);
            if (cmbProd.Items.Count > 0 || cmbProd.DataSource != null)
            {
                if (((DataTable)(cmbProd.DataSource ?? new DataTable())).Rows.Count > 0)
                {
                    var row = ((DataTable)cmbProd.DataSource).Rows[0];
                    fila.IdProducto     = Convert.ToInt32(row["id_producto"]);
                    fila.Nombre         = row["nombre_producto"].ToString();
                    fila.PrecioUnitario = Convert.ToDecimal(row["precio_unitario"]);
                }
            }
            cmbProd.SelectedIndexChanged += (s, e) =>
            {
                var cb = (ComboBox)s;
                if (cb.SelectedIndex < 0 || cb.DataSource == null) return;
                int i   = (int)cb.Tag;
                var row = ((DataTable)cb.DataSource).Rows[cb.SelectedIndex];
                _productos[i].IdProducto     = Convert.ToInt32(row["id_producto"]);
                _productos[i].Nombre         = row["nombre_producto"].ToString();
                _productos[i].PrecioUnitario = Convert.ToDecimal(row["precio_unitario"]);
            };
            pnlFila.Controls.Add(cmbProd);

            var txtCant = new TextBox
            {
                Location    = new Point(380, 2),
                Size        = new Size(160, 30),
                Font        = new Font("Segoe UI", 9),
                BackColor   = ColorInput,
                ForeColor   = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Text        = "1",
                Tag         = idx
            };
            txtCant.TextChanged += (s, e) =>
            {
                int i = (int)((TextBox)s).Tag;
                if (int.TryParse(((TextBox)s).Text, out int q) && q > 0)
                    _productos[i].Cantidad = q;
            };
            pnlFila.Controls.Add(txtCant);

            var cmbUnidad = new ComboBox
            {
                Location = new Point(560, 2),
                Size = new Size(200, 30),
                Font = new Font("Segoe UI", 9),
                BackColor = ColorInput,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Tag = idx,
                Name = "cmbUnidad"
            };

            cmbUnidad.Items.Clear();

            cmbUnidad.Items.Add("Unidad");
            cmbUnidad.Items.Add("Caja");
            cmbUnidad.Items.Add("Docena");
            cmbUnidad.Items.Add("Ramo");
            cmbUnidad.Items.Add("Paquete");
            cmbUnidad.Items.Add("Kg");
            cmbUnidad.Items.Add("Bolsa");

            cmbUnidad.SelectedIndex = 0;

            fila.Unidad = "Unidad";

            cmbUnidad.SelectedIndexChanged += (s, e) =>
            {
                int i = (int)((ComboBox)s).Tag;
                _productos[i].Unidad = ((ComboBox)s).Text;
            };

            pnlFila.Controls.Add(cmbUnidad);

            var btnElim = new Button
            {
                Text      = "🗑",
                Font      = new Font("Segoe UI Emoji", 11),
                Size      = new Size(34, 28),
                Location  = new Point(770, 2),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(150, 45, 45),
                ForeColor = Color.White,
                Cursor    = Cursors.Hand,
                Tag       = pnlFila
            };
            btnElim.FlatAppearance.BorderSize = 0;
            btnElim.Click += (s, e) =>
            {
                if (_productos.Count <= 1) return;
                var fp = (Panel)((Button)s).Tag;
                int i  = (int)fp.Tag;
                _productos.RemoveAt(i);
                RedibujarFilas();
            };
            pnlFila.Controls.Add(btnElim);

            pnlFilas.Controls.Add(pnlFila);
            AjustarAlturaFilas();
        }

        private void RedibujarFilas()
        {
            pnlFilas.Controls.Clear();
            var copia = new List<FilaProductoOC>(_productos);
            _productos.Clear();
            foreach (var f in copia)
            {
                AgregarFila();
                int i = _productos.Count - 1;
                _productos[i].IdProducto     = f.IdProducto;
                _productos[i].Nombre         = f.Nombre;
                _productos[i].Cantidad       = f.Cantidad;
                _productos[i].Unidad         = f.Unidad;
                _productos[i].PrecioUnitario = f.PrecioUnitario;
            }
            AjustarAlturaFilas();
        }

        private void AjustarAlturaFilas()
        {
            pnlFilas.Height = Math.Max(FILA_H, _productos.Count * FILA_H);
        }

        private void BtnGenerar_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;

            var orden = BuildOrden();
            try
            {
                if (_dal.Insertar(orden))
                {
                    MessageBox.Show($"Orden de compra No. {orden.IdOrdenCompra:D4} generada correctamente.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Limpiar();
                    CargarCombos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo guardar la orden:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnImprimir_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;
            var orden = BuildOrden();
            using (var frm = new FrmVistaOrdenCompra(orden))
                frm.ShowDialog(this);
        }

        private void Limpiar()
        {
            dtpFecha.Value   = DateTime.Today;
            dtpEntrega.Value = DateTime.Today.AddDays(2);
            _productos.Clear();
            pnlFilas.Controls.Clear();
            AgregarFila();
        }

        private bool Validar()
        {
            if (cmbProveedor.SelectedValue == null)
            {
                MessageBox.Show("Selecciona un proveedor.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cmbResponsable.SelectedValue == null)
            {
                MessageBox.Show("Selecciona un responsable.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (dtpEntrega.Value.Date < dtpFecha.Value.Date)
            {
                MessageBox.Show("La fecha de entrega no puede ser anterior a la fecha de la orden.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            bool hayProducto = false;
            foreach (var p in _productos)
                if (p.IdProducto > 0 && p.Cantidad > 0) { hayProducto = true; break; }

            if (!hayProducto)
            {
                MessageBox.Show("Agrega al menos un producto con cantidad válida.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private DatosOrdenCompra BuildOrden()
        {
            var prods = new List<FilaProductoOC>();
            foreach (var p in _productos)
                if (p.IdProducto > 0 && p.Cantidad > 0) prods.Add(p);

            return new DatosOrdenCompra
            {
                IdOrdenCompra = _siguienteId,
                FechaOrden    = dtpFecha.Value.Date,
                FechaEntrega  = dtpEntrega.Value.Date,
                IdResponsable = Convert.ToInt32(cmbResponsable.SelectedValue),
                Responsable   = cmbResponsable.Text,
                IdProveedor   = Convert.ToInt32(cmbProveedor.SelectedValue),
                Proveedor     = cmbProveedor.Text,
                Productos     = prods
            };
        }

        private Label Lbl(string text, Font font, Color color, int x, int y)
            => new Label { Text = text, Font = font, ForeColor = color, BackColor = Color.Transparent, AutoSize = true, Location = new Point(x, y) };

        private Button Btn(string texto, Color bg, Color fg, int w, int h)
        {
            var btn = new Button
            {
                Text = texto, Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Size = new Size(w, h), FlatStyle = FlatStyle.Flat,
                BackColor = bg, ForeColor = fg, Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = RP(btn.ClientRectangle, 14))
                {
                    btn.Region = new Region(path);
                    using (var b = new SolidBrush(btn.BackColor)) e.Graphics.FillPath(b, path);
                }
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    e.Graphics.DrawString(btn.Text, btn.Font, new SolidBrush(btn.ForeColor), btn.ClientRectangle, sf);
            };
            return btn;
        }

        public static GraphicsPath RP(Rectangle b, int r)
        {
            int d = r * 2;
            var p = new GraphicsPath();
            p.AddArc(b.X, b.Y, d, d, 180, 90);
            p.AddArc(b.Right - d, b.Y, d, d, 270, 90);
            p.AddArc(b.Right - d, b.Bottom - d, d, d, 0, 90);
            p.AddArc(b.X, b.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        private void frmNuevaOrdenCompra_Load(object sender, EventArgs e)
        {

        }
    }
}
