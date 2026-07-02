using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using FloristeriaBridget.Classes;

namespace FloristeriaBridget.Forms
{
    
    public class FrmProducto : Form
    {
        private readonly ProductoDAL _dal;
        private readonly Producto    _productoOriginal;
        private readonly bool        _esEdicion;

        private Panel          pnlHeader;
        private Label          lblTitulo;

        private Label    lblNombre,    lblCategoria, lblProveedor, lblPrecio, lblFecha;
        private TextBox  txtNombre,    txtPrecio;
        private ComboBox cmbCategoria, cmbProveedor;
        private DateTimePicker dtpFecha;

        private Label   lblStock;
        private TextBox txtStock;

        private Label   lblCantidad, lblPrecioH;
        private TextBox txtCantidad, txtPrecioH;
        private Label   lblInfoStock;

        private Button btnGuardar, btnCancelar;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // FrmProducto
            // 
            this.ClientSize = new System.Drawing.Size(282, 283);
            this.Name = "FrmProducto";
            this.Load += new System.EventHandler(this.FrmProducto_Load);
            this.ResumeLayout(false);

        }

        public FrmProducto(Producto producto, ProductoDAL dal)
        {
            _dal              = dal;
            _productoOriginal = producto;
            _esEdicion        = (producto != null);

            InicializarComponentes();
            CargarCategorias();
            CargarProveedores();

            if (_esEdicion) RellenarFormulario();
        }

        private void InicializarComponentes()
        {
            this.Text            = _esEdicion ? "Editar Producto" : "Agregar Producto";
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.BackColor       = Color.White;

            pnlHeader = new Panel
            {
                BackColor = Color.FromArgb(183, 110, 172),
                Dock      = DockStyle.Top,
                Height    = 55
            };
            lblTitulo = new Label
            {
                Text      = _esEdicion ? "✏  Editar Producto" : "➕  Nuevo Producto",
                Font      = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize  = false,
                Location  = new Point(15, 13),
                Size      = new Size(400, 30)
            };
            pnlHeader.Controls.Add(lblTitulo);
            this.Controls.Add(pnlHeader);

            int top = 75;

            // ── Nombre ────────────────────────────────────────────────
            /*AgregarTexto("Nombre del producto:", out lblNombre, out txtNombre, top);
            top += 50;*/

            AgregarTexto("Nombre del producto:", out lblNombre, out txtNombre, top);
            top += 50;
            txtNombre.KeyPress += (s, ev) =>
            {
                if (!char.IsLetter(ev.KeyChar) && ev.KeyChar != ' ' && ev.KeyChar != (char)Keys.Back)
                    ev.Handled = true;
            };

            AgregarCombo("Categoría:", out lblCategoria, out cmbCategoria, top);
            top += 50;

            AgregarCombo("Proveedor:", out lblProveedor, out cmbProveedor, top);
            top += 50;

            if (_esEdicion)
            {
                AgregarTexto("Cantidad:", out lblCantidad, out txtCantidad, top);
                top += 32;

                lblInfoStock = new Label
                {
                    Text      = "ℹ La diferencia con el stock actual se suma o resta automáticamente.",
                    Font      = new Font("Segoe UI", 7.5f, FontStyle.Italic),
                    ForeColor = Color.FromArgb(130, 80, 130),
                    Location  = new Point(25, top),
                    Size      = new Size(385, 18),
                    AutoSize  = false
                };
                this.Controls.Add(lblInfoStock);
                top += 26;

                AgregarTexto("Precio unitario (L.):", out lblPrecio, out txtPrecio, top);
                top += 50;

                AgregarTexto("Precio histórico (L.):", out lblPrecioH, out txtPrecioH, top);
                top += 50;
            }
            else
            {
                AgregarTexto("Stock:", out lblStock, out txtStock, top);
                top += 50;

                AgregarTexto("Precio unitario (L.):", out lblPrecio, out txtPrecio, top);
                top += 50;

                
            }

            lblFecha = CrearLabel("Fecha de ingreso:", new Point(25, top));
            dtpFecha = new DateTimePicker
            {
                Location = new Point(200, top - 2),
                Size     = new Size(200, 25),
                Format   = DateTimePickerFormat.Short
            };
            this.Controls.Add(lblFecha);
            this.Controls.Add(dtpFecha);
            top += 55;

            this.Size = new Size(440, top + 60);

            btnGuardar = new Button
            {
                Text      = _esEdicion ? "💾 Guardar Cambios" : "✅ Agregar",
                Location  = new Point(70, top),
                Size      = new Size(155, 36),
                BackColor = Color.FromArgb(183, 110, 172),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += btnGuardar_Click;

            btnCancelar = new Button
            {
                Text      = "Cancelar",
                Location  = new Point(245, top),
                Size      = new Size(110, 36),
                BackColor = Color.FromArgb(200, 200, 200),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 10),
                Cursor    = Cursors.Hand
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            this.Controls.Add(btnGuardar);
            this.Controls.Add(btnCancelar);
        }

        private void FrmProducto_Load(object sender, EventArgs e)
        {

        }

        private void AgregarTexto(string etiqueta, out Label lbl, out TextBox txt, int top)
        {
            lbl = CrearLabel(etiqueta, new Point(25, top));
            txt = new TextBox
            {
                Location = new Point(200, top - 2),
                Size     = new Size(200, 25),
                Font     = new Font("Segoe UI", 10)
            };
            this.Controls.Add(lbl);
            this.Controls.Add(txt);
        }

        private void AgregarCombo(string etiqueta, out Label lbl, out ComboBox cmb, int top)
        {
            lbl = CrearLabel(etiqueta, new Point(25, top));
            cmb = new ComboBox
            {
                Location      = new Point(200, top - 2),
                Size          = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = new Font("Segoe UI", 10)
            };
            this.Controls.Add(lbl);
            this.Controls.Add(cmb);
        }

        private Label CrearLabel(string texto, Point ubicacion) =>
            new Label
            {
                Text      = texto,
                Location  = ubicacion,
                AutoSize  = true,
                Font      = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 40, 80)
            };

        private void CargarCategorias()
        {
            DataTable dt = _dal.ObtenerCategorias();
            cmbCategoria.DataSource    = dt;
            cmbCategoria.DisplayMember = "categoria_nom";
            cmbCategoria.ValueMember   = "id_categoria";
        }

        private void CargarProveedores()
        {
            DataTable dt = _dal.ObtenerProveedores();
            cmbProveedor.DataSource    = dt;
            cmbProveedor.DisplayMember = "nombre_proveedor";
            cmbProveedor.ValueMember   = "id_proveedor";
        }

        private void RellenarFormulario()
        {
            txtNombre.Text   = _productoOriginal.NombreProducto;
            txtCantidad.Text = _productoOriginal.Stock.ToString();
            txtPrecio.Text   = _productoOriginal.PrecioUnitario.ToString("N2");
            txtPrecioH.Text  = _productoOriginal.PrecioHistorico.ToString("N2");
            dtpFecha.Value   = _productoOriginal.FechaIngreso;

            if (cmbCategoria.DataSource != null)
                cmbCategoria.SelectedValue = _productoOriginal.IdCategoria;

            if (cmbProveedor.DataSource != null && _productoOriginal.IdProveedor > 0)
                cmbProveedor.SelectedValue = _productoOriginal.IdProveedor;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            if (_esEdicion)
            {
                int cantidadIngresada = int.Parse(txtCantidad.Text);
                int stockAnterior     = _productoOriginal.Stock;
                int diferencia        = cantidadIngresada - stockAnterior;
                int nuevoStock        = stockAnterior + diferencia; 

                Producto p = new Producto
                {
                    IdProducto      = _productoOriginal.IdProducto,
                    NombreProducto  = txtNombre.Text.Trim(),
                    IdCategoria     = Convert.ToInt32(cmbCategoria.SelectedValue),
                    IdProveedor     = Convert.ToInt32(cmbProveedor.SelectedValue),
                    Stock           = nuevoStock,
                    PrecioUnitario  = decimal.Parse(txtPrecio.Text),
                    PrecioHistorico = decimal.Parse(txtPrecioH.Text),
                    FechaIngreso    = dtpFecha.Value,
                    Cantidad        = cantidadIngresada
                };

                if (_dal.Actualizar(p))
                {
                    string signo = diferencia >= 0 ? "+" : "";
                    MessageBox.Show(
                        $"Producto actualizado correctamente.\n" +
                        $"Stock: {stockAnterior} → {nuevoStock}  ({signo}{diferencia})",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                    MostrarError("No se pudo actualizar el producto.");
            }
            else
            {
                int stockInicial = int.Parse(txtStock.Text);

                Producto p = new Producto
                {
                    IdProducto      = _dal.ObtenerSiguienteId(),
                    NombreProducto  = txtNombre.Text.Trim(),
                    IdCategoria     = Convert.ToInt32(cmbCategoria.SelectedValue),
                    IdProveedor     = Convert.ToInt32(cmbProveedor.SelectedValue),
                    Stock           = stockInicial,
                    PrecioUnitario  = decimal.Parse(txtPrecio.Text),
                    PrecioHistorico = 0,          
                    FechaIngreso    = dtpFecha.Value,
                    Cantidad        = stockInicial
                };

                if (_dal.Insertar(p))
                {
                    MessageBox.Show("Producto agregado correctamente.", "Éxito",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                    MostrarError("No se pudo agregar el producto.");
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            { MostrarError("El nombre del producto es obligatorio."); return false; }

            if (cmbCategoria.SelectedValue == null)
            { MostrarError("Selecciona una categoría."); return false; }

            if (cmbProveedor.SelectedValue == null)
            { MostrarError("Selecciona un proveedor."); return false; }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio <= 0)
            { MostrarError("El precio unitario debe ser mayor que 0."); return false; }

            if (_esEdicion)
            {
                if (!int.TryParse(txtCantidad.Text, out int cant) || cant < 0)
                { MostrarError("La cantidad debe ser un número entero no negativo."); return false; }

                if (!decimal.TryParse(txtPrecioH.Text, out _))
                { MostrarError("El precio histórico debe ser un número válido."); return false; }
            }
            else
            {
                if (!int.TryParse(txtStock.Text, out int stock) || stock < 0)
                { MostrarError("El stock debe ser un número entero no negativo."); return false; }
            }

            return true;
        }

        private void MostrarError(string msg) =>
            MessageBox.Show(msg, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
