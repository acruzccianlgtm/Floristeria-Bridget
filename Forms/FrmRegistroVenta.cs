using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FloristeriaBridget.Forms
{
    public partial class FrmRegistroVenta : Form
    {
        private static readonly Color ColorHeader = Color.FromArgb(185, 130, 195);
        private static readonly Color ColorFondo = Color.FromArgb(245, 235, 245);
        private static readonly Color ColorPanel = Color.FromArgb(235, 250, 235);
        private static readonly Color ColorInput = Color.FromArgb(215, 175, 210);
        private static readonly Color ColorAccent = Color.FromArgb(175, 60, 145);
        private static readonly Color ColorBotonVerde = Color.FromArgb(170, 220, 120);
        private static readonly Color ColorTotalBg = Color.FromArgb(240, 170, 190);

        private const string ConnStr =
            "Server=localhost;Database=floristeria2;Trusted_Connection=True;";

        private readonly List<FilaProducto> _productos = new List<FilaProducto>();
        private int _contadorFactura = 3153; 

        private ComboBox cmbCliente;
        private DateTimePicker dtpFecha;
        private ComboBox cmbMetodoPago;
        private Panel pnlFilas;
        private Label lblSubtotalVal, lblImpuestoVal, lblTotalVal;
        private Label lblNumFactura;

        private const int Y_ENCAB = 15;
        private const int Y_SEP = 75;
        private const int Y_CLIENTE = 88;
        private const int Y_METODO = 158;
        private const int Y_PRODTIT = 228;
        private const int Y_COLHEAD = 258;
        private const int Y_FILAS = 278;
        private const int FILA_H = 38;
        private const int MAX_FILAS = 5;
        private const int Y_TOTALES = 478;
        private const int Y_BOTONES = 570;
        private const int PANEL_H = 625;

        public FrmRegistroVenta()
        {
            InitializeComponent();
            ObtenerSiguienteNumeroFactura(); 
            ConfigurarForm();
            ConstruirUI();
            CargarClientes();
        }

        private void ObtenerSiguienteNumeroFactura()
        {
            try
            {
                using (var con = new SqlConnection(ConnStr))
                {
                    con.Open();
                    string query = "SELECT ISNULL(MAX(num_factura), 3153) FROM Factura";
                    using (var cmd = new SqlCommand(query, con))
                    {
                        int maxId = Convert.ToInt32(cmd.ExecuteScalar());
                        _contadorFactura = maxId + 1; 
                    }
                }
            }
            catch
            {
                _contadorFactura++; 
            }
        }

        private void ConfigurarForm()
        {
            Text = "Floristería Bridget – Nueva Factura";
            Size = new Size(960, 760);
            MinimumSize = new Size(960, 760);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = ColorFondo;
            DoubleBuffered = true;
        }

        private void ConstruirUI()
        {
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = ColorHeader };
            Controls.Add(pnlHeader);

            pnlHeader.Controls.Add(Lbl("🌸", new Font("Segoe UI Emoji", 22), Color.White, 18, 10));
            pnlHeader.Controls.Add(Lbl("Floristería Bridget", new Font("Segoe UI", 17, FontStyle.Bold), Color.White, 75, 8));
            pnlHeader.Controls.Add(Lbl("Nueva Factura", new Font("Segoe UI", 10), Color.FromArgb(240, 215, 240), 78, 38));

            var btnVolver = Btn("⬅  Volver al Menú", Color.FromArgb(240, 220, 240), Color.FromArgb(130, 40, 110), 140, 34);
            btnVolver.Location = new Point(800, 18);
            btnVolver.Click += (s, e) => Close();
            pnlHeader.Controls.Add(btnVolver);

            var pnlCuerpo = new Panel
            {
                Location = new Point(0, 70),
                Size = new Size(960, 690),
                BackColor = ColorFondo,
                AutoScroll = true
            };
            pnlCuerpo.Paint += PintarFondoFloral;
            Controls.Add(pnlCuerpo);

            var pnlMain = new Panel
            {
                Location = new Point(28, 18),
                Size = new Size(896, PANEL_H),
                BackColor = ColorPanel
            };
            pnlMain.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = RP(((Panel)s).ClientRectangle, 16))
                    ((Panel)s).Region = new Region(path);
            };
            pnlCuerpo.Controls.Add(pnlMain);

            pnlMain.Controls.Add(Lbl("📄", new Font("Segoe UI Emoji", 20), ColorAccent, 20, Y_ENCAB + 4));
            pnlMain.Controls.Add(Lbl("Crear Factura", new Font("Segoe UI", 14, FontStyle.Bold), Color.FromArgb(50, 50, 80), 75, Y_ENCAB + 2));

            lblNumFactura = Lbl($"No. {_contadorFactura:D5}", new Font("Segoe UI", 9), Color.Gray, 75, Y_ENCAB + 28);
            pnlMain.Controls.Add(lblNumFactura);

            pnlMain.Controls.Add(new Label
            {
                BorderStyle = BorderStyle.Fixed3D,
                Size = new Size(856, 2),
                Location = new Point(20, Y_SEP),
                BackColor = Color.FromArgb(160, 100, 160)
            });

            pnlMain.Controls.Add(Lbl("Cliente *", new Font("Segoe UI", 10), ColorAccent, 20, Y_CLIENTE));
            cmbCliente = new ComboBox
            {
                Location = new Point(20, Y_CLIENTE + 22),
                Size = new Size(380, 34),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = ColorInput,
                FlatStyle = FlatStyle.Flat
            };
            pnlMain.Controls.Add(cmbCliente);

            pnlMain.Controls.Add(Lbl("Fecha *", new Font("Segoe UI", 10), ColorAccent, 450, Y_CLIENTE));
            dtpFecha = new DateTimePicker
            {
                Location = new Point(450, Y_CLIENTE + 22),
                Size = new Size(280, 34),
                Font = new Font("Segoe UI", 10),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };
            pnlMain.Controls.Add(dtpFecha);

            pnlMain.Controls.Add(Lbl("Método de Pago *", new Font("Segoe UI", 10), ColorAccent, 20, Y_METODO));
            cmbMetodoPago = new ComboBox
            {
                Location = new Point(20, Y_METODO + 22),
                Size = new Size(380, 34),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = ColorInput,
                FlatStyle = FlatStyle.Flat
            };
            cmbMetodoPago.Items.AddRange(new object[] {
                "Efectivo", "Tarjeta de Crédito", "Tarjeta de Débito", "Transferencia Bancaria" });
            cmbMetodoPago.SelectedIndex = 0;
            pnlMain.Controls.Add(cmbMetodoPago);

            pnlMain.Controls.Add(Lbl("Productos *", new Font("Segoe UI", 13, FontStyle.Bold), ColorAccent, 20, Y_PRODTIT));

            var btnAgregar = Btn("➕  Agregar Productos", ColorBotonVerde, Color.FromArgb(50, 110, 30), 168, 30);
            btnAgregar.Location = new Point(706, Y_PRODTIT - 2);
            btnAgregar.Click += (s, e) => AgregarFila();
            pnlMain.Controls.Add(btnAgregar);

            pnlMain.Controls.Add(Lbl("Producto", new Font("Segoe UI", 9, FontStyle.Bold), ColorAccent, 20, Y_COLHEAD));
            pnlMain.Controls.Add(Lbl("Cantidad", new Font("Segoe UI", 9, FontStyle.Bold), ColorAccent, 240, Y_COLHEAD));
            pnlMain.Controls.Add(Lbl("Precio Unitario", new Font("Segoe UI", 9, FontStyle.Bold), ColorAccent, 390, Y_COLHEAD));
            pnlMain.Controls.Add(Lbl("Total a Pagar", new Font("Segoe UI", 9, FontStyle.Bold), ColorAccent, 580, Y_COLHEAD));

            pnlFilas = new Panel
            {
                Location = new Point(20, Y_FILAS),
                Size = new Size(856, MAX_FILAS * FILA_H),
                BackColor = ColorPanel,
                AutoScroll = false
            };
            pnlMain.Controls.Add(pnlFilas);

            var pnlTot = new Panel
            {
                Location = new Point(460, Y_TOTALES),
                Size = new Size(416, 88),
                BackColor = Color.FromArgb(245, 245, 230)
            };
            pnlTot.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = RP(((Panel)s).ClientRectangle, 10))
                    ((Panel)s).Region = new Region(path);
            };
            pnlMain.Controls.Add(pnlTot);

            pnlTot.Controls.Add(Lbl("Subtotal:", new Font("Segoe UI", 9), Color.FromArgb(60, 60, 60), 16, 8));
            pnlTot.Controls.Add(Lbl("Impuesto (15%):", new Font("Segoe UI", 9), Color.FromArgb(60, 60, 60), 16, 30));

            pnlTot.Controls.Add(new Label
            {
                BorderStyle = BorderStyle.Fixed3D,
                Size = new Size(390, 2),
                Location = new Point(12, 54),
                BackColor = Color.Gray
            });

            pnlTot.Controls.Add(Lbl("Total:", new Font("Segoe UI", 10, FontStyle.Bold), Color.FromArgb(40, 40, 40), 16, 62));

            lblSubtotalVal = new Label { Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(60, 60, 60), BackColor = Color.Transparent, AutoSize = true, Location = new Point(280, 8), Text = "L. 0.00" };
            lblImpuestoVal = new Label { Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(60, 60, 60), BackColor = Color.Transparent, AutoSize = true, Location = new Point(280, 30), Text = "L. 0.00" };
            lblTotalVal = new Label { Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.FromArgb(40, 40, 40), BackColor = Color.Transparent, AutoSize = true, Location = new Point(260, 60), Text = "L. 0.00" };
            pnlTot.Controls.Add(lblSubtotalVal);
            pnlTot.Controls.Add(lblImpuestoVal);
            pnlTot.Controls.Add(lblTotalVal);

            var btnGen = Btn("Generar Factura", ColorBotonVerde, Color.FromArgb(40, 100, 20), 150, 38);
            btnGen.Location = new Point(350, Y_BOTONES);
            btnGen.Click += BtnGenerar_Click;
            pnlMain.Controls.Add(btnGen);

            var btnImp = Btn("Imprimir", ColorBotonVerde, Color.FromArgb(40, 100, 20), 110, 38);
            btnImp.Location = new Point(514, Y_BOTONES);
            btnImp.Click += BtnImprimir_Click;
            pnlMain.Controls.Add(btnImp);

            var btnLim = Btn("Limpiar", ColorBotonVerde, Color.FromArgb(40, 100, 20), 100, 38);
            btnLim.Location = new Point(636, Y_BOTONES);
            btnLim.Click += BtnLimpiar_Click;
            pnlMain.Controls.Add(btnLim);

            AgregarFila();
        }

        private void CargarClientes()
        {
            try
            {
                using (var con = new SqlConnection(ConnStr))
                {
                    con.Open();
                    var dt = new DataTable();
                    new SqlDataAdapter("SELECT id_cliente, nombre FROM Cliente ORDER BY nombre", con).Fill(dt);

                    cmbCliente.DisplayMember = "nombre";
                    cmbCliente.ValueMember = "id_cliente";
                    cmbCliente.DataSource = dt;

                    if (dt.Rows.Count > 0)
                        cmbCliente.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo cargar clientes:\n{ex.Message}", "BD", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private DataTable CargarProductosBD()
        {
            try
            {
                using (var con = new SqlConnection(ConnStr))
                {
                    con.Open();
                    var dt = new DataTable();
                    new SqlDataAdapter("SELECT id_producto, nombre_producto, precio_unitario FROM Producto WHERE activo=1 ORDER BY nombre_producto", con).Fill(dt);
                    return dt;
                }
            }
            catch
            {
                return new DataTable();
            }
        }

        private void AgregarFila()
        {
            int idx = _productos.Count;
            var fila = new FilaProducto();
            _productos.Add(fila);

            var pnlFila = new Panel
            {
                Location = new Point(0, idx * FILA_H),
                Size = new Size(856, FILA_H - 2),
                BackColor = ColorPanel,
                Tag = idx
            };

            var dtProds = CargarProductosBD();
            var cmbProd = new ComboBox
            {
                Location = new Point(0, 2),
                Size = new Size(210, 30),
                Font = new Font("Segoe UI", 9),
                BackColor = ColorInput,
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Tag = idx
            };
            if (dtProds.Rows.Count > 0)
            {
                cmbProd.DisplayMember = "nombre_producto";
                cmbProd.ValueMember = "id_producto";
                cmbProd.DataSource = dtProds;
                fila.Nombre = dtProds.Rows[0]["nombre_producto"].ToString();
                fila.PrecioUnitario = Convert.ToDecimal(dtProds.Rows[0]["precio_unitario"]);
            }
            cmbProd.SelectedIndexChanged += (s, e) =>
            {
                int i = (int)((ComboBox)s).Tag;
                var row = ((DataTable)((ComboBox)s).DataSource).Rows[((ComboBox)s).SelectedIndex];
                _productos[i].Nombre = row["nombre_producto"].ToString();
                _productos[i].PrecioUnitario = Convert.ToDecimal(row["precio_unitario"]);

                ActualizarPrecioEnFila(pnlFila, i);
                RecalcularTotales();
            };
            pnlFila.Controls.Add(cmbProd);

            var txtCant = new TextBox
            {
                Location = new Point(218, 2),
                Size = new Size(140, 26),
                Font = new Font("Segoe UI", 10),
                BackColor = ColorInput,
                ForeColor = Color.FromArgb(50, 20, 50),
                BorderStyle = BorderStyle.FixedSingle,
                Text = "1",
                Tag = idx,
                Name = $"txtCant_{idx}"
            };
            txtCant.TextChanged += (s, e) =>
            {
                int i = (int)((TextBox)s).Tag;
                if (int.TryParse(((TextBox)s).Text, out int q) && q > 0)
                    _productos[i].Cantidad = q;
                ActualizarTotalFila(pnlFila, i);
                RecalcularTotales();
            };
            pnlFila.Controls.Add(txtCant);

            var txtPrecio = new TextBox
            {
                Location = new Point(366, 2),
                Size = new Size(178, 26),
                Font = new Font("Segoe UI", 10),
                BackColor = ColorInput,
                ForeColor = Color.FromArgb(50, 20, 50),
                BorderStyle = BorderStyle.FixedSingle,
                Text = fila.PrecioUnitario.ToString("N2"),
                ReadOnly = true,
                Tag = idx,
                Name = $"txtPrecio_{idx}"
            };
            pnlFila.Controls.Add(txtPrecio);

            var txtTotal = new TextBox
            {
                Location = new Point(552, 2),
                Size = new Size(196, 26),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = ColorTotalBg,
                ForeColor = Color.FromArgb(80, 20, 40),
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                Text = "L. 0.00",
                Tag = idx,
                Name = $"txtTotal_{idx}"
            };
            pnlFila.Controls.Add(txtTotal);

            var btnElim = new Button
            {
                Text = "🗑",
                Font = new Font("Segoe UI Emoji", 11),
                Size = new Size(34, 28),
                Location = new Point(756, 2),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(220, 70, 70),
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Tag = pnlFila
            };
            btnElim.FlatAppearance.BorderSize = 0;
            btnElim.Click += (s, e) =>
            {
                if (_productos.Count <= 1) return;
                var fp = (Panel)((Button)s).Tag;
                int i = (int)fp.Tag;
                _productos.RemoveAt(i);
                RedibujarFilas();
                RecalcularTotales();
            };
            pnlFila.Controls.Add(btnElim);

            pnlFilas.Controls.Add(pnlFila);

            ActualizarTotalFila(pnlFila, idx);
            RecalcularTotales();
            AjustarAlturaFilas();
        }

        private void ActualizarPrecioEnFila(Panel pnlFila, int idx)
        {
            foreach (Control c in pnlFila.Controls)
                if (c is TextBox t && t.Name == $"txtPrecio_{idx}")
                    t.Text = _productos[idx].PrecioUnitario.ToString("N2");
        }

        private void ActualizarTotalFila(Panel pnlFila, int idx)
        {
            foreach (Control c in pnlFila.Controls)
                if (c is TextBox t && t.Name == $"txtTotal_{idx}")
                    t.Text = $"L. {_productos[idx].Total:N2}";
        }

        private void RedibujarFilas()
        {
            pnlFilas.Controls.Clear();
            var copia = new List<FilaProducto>(_productos);
            _productos.Clear();
            foreach (var f in copia)
            {
                AgregarFila();
                int i = _productos.Count - 1;
                _productos[i].Nombre = f.Nombre;
                _productos[i].Cantidad = f.Cantidad;
                _productos[i].PrecioUnitario = f.PrecioUnitario;
            }
            AjustarAlturaFilas();
        }

        private void AjustarAlturaFilas()
        {
            int h = Math.Max(FILA_H, _productos.Count * FILA_H);
            pnlFilas.Height = h;
        }

        private void RecalcularTotales()
        {
            decimal sub = 0;
            foreach (var p in _productos) sub += p.Total;
            decimal imp = sub * 0.15m;
            decimal total = sub + imp;
            lblSubtotalVal.Text = $"L. {sub:N2}";
            lblImpuestoVal.Text = $"L. {imp:N2}";
            lblTotalVal.Text = $"L. {total:N2}";
        }

        private void BtnGenerar_Click(object sender, EventArgs e)
        {
            if (!Validar())
                return;

            if (GuardarVenta())
            {
                new FrmFactura(BuildFactura()).ShowDialog(this);
                ObtenerSiguienteNumeroFactura();
                lblNumFactura.Text = $"No. {_contadorFactura:D5}";
                BtnLimpiar_Click(null, null);
            }
        }

        private bool GuardarVenta()
        {
            using (SqlConnection cn = new SqlConnection(ConnStr))
            {
                cn.Open();
                SqlTransaction trans = cn.BeginTransaction();

                try
                {
                   
                    string sqlFactura = @"
                INSERT INTO Factura
                (num_factura, fecha_factura, id_cliente, metodo_pago)
                VALUES
                (@num, @fecha, @cliente, @metodo)";

                    using (SqlCommand cmdFactura = new SqlCommand(sqlFactura, cn, trans))
                    {
                        cmdFactura.Parameters.Add("@num", SqlDbType.Int).Value = _contadorFactura;
                        cmdFactura.Parameters.Add("@fecha", SqlDbType.Date).Value = dtpFecha.Value.Date;
                        cmdFactura.Parameters.Add("@cliente", SqlDbType.BigInt).Value = Convert.ToInt64(cmbCliente.SelectedValue);
                        cmdFactura.Parameters.Add("@metodo", SqlDbType.VarChar, 50).Value = cmbMetodoPago.Text;

                        cmdFactura.ExecuteNonQuery();
                    }

                    string sqlDetalle = @"
                INSERT INTO Detalle_Factura
                (NumFactura, IdProducto, Cantidad)
                VALUES
                (@factura, @producto, @cantidad)";

                    string sqlStock = @"
                UPDATE Producto
                SET stock = stock - @cantidad
                WHERE id_producto = @producto";

                    using (SqlCommand cmdDetalle = new SqlCommand(sqlDetalle, cn, trans))
                    using (SqlCommand cmdStock = new SqlCommand(sqlStock, cn, trans))
                    {
                        cmdDetalle.Parameters.Add("@factura", SqlDbType.Int);
                        cmdDetalle.Parameters.Add("@producto", SqlDbType.Int);
                        cmdDetalle.Parameters.Add("@cantidad", SqlDbType.Int);

                        cmdStock.Parameters.Add("@producto", SqlDbType.Int);
                        cmdStock.Parameters.Add("@cantidad", SqlDbType.Int);

                        foreach (Control c in pnlFilas.Controls)
                        {
                            Panel fila = c as Panel;

                            if (fila == null)
                                continue;

                            ComboBox cmb = null;
                            TextBox txtCantidad = null;

                            foreach (Control x in fila.Controls)
                            {
                                if (x is ComboBox)
                                    cmb = (ComboBox)x;

                                if (x is TextBox && x.Name.StartsWith("txtCant"))
                                    txtCantidad = (TextBox)x;
                            }

                            if (cmb == null || txtCantidad == null)
                                continue;

                            int idProducto = Convert.ToInt32(cmb.SelectedValue);
                            int cantidad = Convert.ToInt32(txtCantidad.Text);

                            SqlCommand cmdVerificar = new SqlCommand(
                                "SELECT stock FROM Producto WHERE id_producto = @producto",
                                cn,
                                trans);

                            cmdVerificar.Parameters.AddWithValue("@producto", idProducto);

                            int stockDisponible = Convert.ToInt32(cmdVerificar.ExecuteScalar());

                            if (cantidad > stockDisponible)
                            {
                                MessageBox.Show(
                                    "No hay suficiente stock para el producto seleccionado.\n\n" +
                                    "Disponible: " + stockDisponible +
                                    "\nSolicitado: " + cantidad,
                                    "Stock insuficiente",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                                trans.Rollback();
                                return false;
                            }

                            cmdDetalle.Parameters["@factura"].Value = _contadorFactura;
                            cmdDetalle.Parameters["@producto"].Value = idProducto;
                            cmdDetalle.Parameters["@cantidad"].Value = cantidad;

                            cmdDetalle.ExecuteNonQuery();

                            cmdStock.Parameters["@producto"].Value = idProducto;
                            cmdStock.Parameters["@cantidad"].Value = cantidad;

                            cmdStock.ExecuteNonQuery();
                        }
                    }

                    trans.Commit();

                    MessageBox.Show(
                        "Venta registrada correctamente.",
                        "Éxito",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return true;
                }
                catch (Exception ex)
                {
                    try
                    {
                        trans.Rollback();
                    }
                    catch { }

                    MessageBox.Show(
                        "Ocurrió un error al guardar la venta:\n\n" + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return false;
                }
            }
        }

        private void BtnImprimir_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;
            var frm = new FrmFactura(BuildFactura());
            frm.ShowDialog(this);
            frm.ImprimirDirecto();
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            cmbMetodoPago.SelectedIndex = 0;
            dtpFecha.Value = DateTime.Today;
            _productos.Clear();
            pnlFilas.Controls.Clear();
            AgregarFila();
            RecalcularTotales();
        }

        private bool Validar()
        {
            if (cmbCliente.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCliente.Focus(); return false;
            }
            bool ok = false;
            foreach (var p in _productos)
                if (!string.IsNullOrWhiteSpace(p.Nombre) && p.Cantidad > 0 && p.PrecioUnitario > 0)
                { ok = true; break; }
            if (!ok)
            {
                MessageBox.Show("Agrega al menos un producto con cantidad válida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private DatosFactura BuildFactura()
        {
            decimal sub = 0;
            var prods = new List<FilaProducto>();
            foreach (var p in _productos)
                if (!string.IsNullOrWhiteSpace(p.Nombre) && p.Cantidad > 0)
                { prods.Add(p); sub += p.Total; }

            return new DatosFactura
            {
                NumeroFactura = _contadorFactura,
                Cliente = cmbCliente.Text,
                Fecha = dtpFecha.Value,
                MetodoPago = cmbMetodoPago.SelectedItem?.ToString() ?? "",
                Productos = prods,
                Subtotal = sub,
                PorcentajeDesc = 0m,
                PorcentajeImp = 0.15m
            };
        }

        private Label Lbl(string text, Font font, Color color, int x, int y)
            => new Label { Text = text, Font = font, ForeColor = color, BackColor = Color.Transparent, AutoSize = true, Location = new Point(x, y) };

        private Button Btn(string texto, Color bg, Color fg, int w, int h)
        {
            var btn = new Button
            {
                Text = texto,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Size = new Size(w, h),
                FlatStyle = FlatStyle.Flat,
                BackColor = bg,
                ForeColor = fg,
                Cursor = Cursors.Hand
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
                    e.Graphics.DrawString(btn.Text, btn.Font, new SolidBrush(btn.ForeColor), btn.ClientRectangle, sf); // <- CORREGIDO AQUÍ
            };
            return btn;
        }

        private void PintarFondoFloral(object sender, PaintEventArgs e)
        {
            var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
            Color[] c = { Color.FromArgb(20, 210, 130, 160), Color.FromArgb(18, 230, 160, 180), Color.FromArgb(15, 255, 200, 210) };
            (int x, int y, int r)[] pts = { (50, 550, 45), (900, 80, 40), (920, 630, 55), (30, 80, 35), (480, 670, 42) };
            foreach (var (fx, fy, fr) in pts)
                for (int a = 0; a < 5; a++)
                {
                    double ang = a * 72 * Math.PI / 180;
                    int px = (int)(fx + Math.Cos(ang) * fr); int py = (int)(fy + Math.Sin(ang) * fr); int pr = fr / 2 + 2;
                    using (var b = new SolidBrush(c[a % c.Length])) g.FillEllipse(b, px - pr, py - pr, pr * 2, pr * 2);
                }
        }

        private void FrmRegistroVenta_Load(object sender, EventArgs e) { }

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

        public static GraphicsPath RoundedPath(Rectangle b, int r) => RP(b, r);
    }
}