using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace FloristeriaBridget.Forms
{
    
    public partial class FrmFactura : Form
    {
        private readonly DatosFactura _datos;
        private PrintDocument _printDoc;

        
        private static readonly Color ColorHeader   = Color.FromArgb(185, 130, 195);
        private static readonly Color ColorAccent   = Color.FromArgb(175, 60, 145);
        private static readonly Color ColorTabHead  = Color.FromArgb(230, 190, 210);
        private static readonly Color ColorTabBorde = Color.FromArgb(200, 160, 190);
        private static readonly Color ColorTotalBox = Color.FromArgb(240, 190, 200);
        private static readonly Color ColorMetodBox = Color.FromArgb(240, 205, 200);
        private static readonly Color ColorFondo    = Color.White;

        public FrmFactura(DatosFactura datos)
        {
            _datos = datos;
            InitializeComponent();
            ConfigurarForm();
            ConstruirUI();
            PreparePrint();
        }

        private void ConfigurarForm()
        {
            Text            = $"Factura No. {_datos.NumeroFactura:D4}";
            Size            = new Size(640, 820);
            MinimumSize     = new Size(640, 820);
            StartPosition   = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox     = false;
            BackColor       = Color.FromArgb(245, 240, 245);
            DoubleBuffered  = true;
        }

        private void ConstruirUI()
        {
            var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.Transparent };
            Controls.Add(scroll);

            var hoja = new Panel
            {
                Location  = new Point(30, 20),
                Size      = new Size(570, 730),
                BackColor = Color.White
            };
            hoja.Paint += Hoja_Paint;
            scroll.Controls.Add(hoja);

            var pnlBotones = new Panel
            {
                Location  = new Point(0, 760),
                Size      = new Size(600, 50),
                BackColor = Color.Transparent
            };
            scroll.Controls.Add(pnlBotones);

            var btnImprimir = CrearBoton("🖨  Imprimir", Color.FromArgb(170, 220, 120), Color.FromArgb(40, 100, 20), 130, 36);
            btnImprimir.Location = new Point(200, 7);
            btnImprimir.Click   += (s, e) => ImprimirDirecto();
            pnlBotones.Controls.Add(btnImprimir);

            var btnCerrar = CrearBoton("✖  Cerrar", Color.FromArgb(220, 180, 210), ColorAccent, 110, 36);
            btnCerrar.Location = new Point(345, 7);
            btnCerrar.Click   += (s, e) => this.Close();
            pnlBotones.Controls.Add(btnCerrar);
        }

        
        private void Hoja_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode     = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int w  = 570;
            int y  = 0;

            PintarFondoFloral(g, w, 730);

            g.DrawString("🌸", new Font("Segoe UI Emoji", 20), new SolidBrush(Color.FromArgb(200, 100, 150)), 18, 18);
            g.DrawString("Floristería Bridget", new Font("Segoe UI", 14, FontStyle.Bold),
                         new SolidBrush(ColorAccent), 65, 16);
            g.DrawString("Hacemos que tus sentimientos florezcan",
                         new Font("Segoe UI", 8), Brushes.Gray, 65, 38);
            g.DrawString("Dirección: 1ra calle de los alcaldes, Tegucigalpa\nTeléfono: +504 9612-6588",
                         new Font("Segoe UI", 7.5f), Brushes.Gray, 18, 58);

            using (var sf = new StringFormat { Alignment = StringAlignment.Far })
            {
                g.DrawString("Factura", new Font("Segoe UI", 14, FontStyle.Bold),
                             new SolidBrush(ColorAccent), new RectangleF(0, 16, w - 18, 22), sf);
                g.DrawString($"No. de Factura\nF-{_datos.NumeroFactura:D4}\nFecha de generación\n{_datos.Fecha:d 'de' MMMM 'de' yyyy}",
                             new Font("Segoe UI", 8), Brushes.Gray,
                             new RectangleF(0, 42, w - 18, 60), sf);
            }
            y = 100;

            g.DrawLine(new Pen(Color.FromArgb(180, 140, 180), 1), 18, y, w - 18, y);
            y += 12;

            g.DrawString("Facturado a:", new Font("Segoe UI", 9), Brushes.Gray, 18, y);
            y += 20;
            g.DrawString(_datos.Cliente, new Font("Segoe UI", 13, FontStyle.Bold),
                         new SolidBrush(Color.FromArgb(40, 40, 60)), 30, y);
            y += 36;

            g.DrawString("DETALLE DE PRODUCTOS:", new Font("Segoe UI", 10, FontStyle.Bold),
                         new SolidBrush(Color.FromArgb(40, 40, 60)), 18, y);
            y += 22;

            int[] colX  = { 18, 200, 320, 440 };
            string[] colH = { "Producto", "Cantidad", "Precio Unitario", "Total" };
            using (var hBrush = new SolidBrush(ColorTabHead))
                g.FillRectangle(hBrush, 18, y, w - 36, 26);
            using (var pen = new Pen(ColorTabBorde))
                g.DrawRectangle(pen, 18, y, w - 36, 26);

            for (int i = 0; i < colH.Length; i++)
            {
                var sf = i == 0
                    ? new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center }
                    : new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(colH[i], new Font("Segoe UI", 8.5f, FontStyle.Bold),
                             new SolidBrush(ColorAccent),
                             new RectangleF(colX[i] + 4, y, (i < 3 ? colX[i + 1] : w - 18) - colX[i] - 4, 26), sf);
            }
            foreach (var cx in new[] { colX[1], colX[2], colX[3] })
                g.DrawLine(new Pen(ColorTabBorde), cx, y, cx, y + 26);
            y += 26;

            bool alterno = false;
            foreach (var prod in _datos.Productos)
            {
                if (alterno)
                    g.FillRectangle(new SolidBrush(Color.FromArgb(15, 200, 150, 180)), 18, y, w - 36, 24);

                g.DrawRectangle(new Pen(ColorTabBorde, 0.5f), 18, y, w - 36, 24);
                foreach (var cx in new[] { colX[1], colX[2], colX[3] })
                    g.DrawLine(new Pen(ColorTabBorde, 0.5f), cx, y, cx, y + 24);

                var sfC = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                var sfL = new StringFormat { LineAlignment = StringAlignment.Center };
                g.DrawString(prod.Nombre, new Font("Segoe UI", 8.5f), Brushes.Black,
                             new RectangleF(colX[0] + 4, y, colX[1] - colX[0] - 4, 24), sfL);
                g.DrawString(prod.Cantidad.ToString(), new Font("Segoe UI", 8.5f), Brushes.Black,
                             new RectangleF(colX[1], y, colX[2] - colX[1], 24), sfC);
                g.DrawString($"L. {prod.PrecioUnitario:N2}", new Font("Segoe UI", 8.5f), Brushes.Black,
                             new RectangleF(colX[2], y, colX[3] - colX[2], 24), sfC);
                g.DrawString($"L. {prod.Total:N2}", new Font("Segoe UI", 8.5f), Brushes.Black,
                             new RectangleF(colX[3], y, w - 18 - colX[3], 24), sfC);
                y += 24;
                alterno = !alterno;
            }
            y += 16;

            using (var path = FrmRegistroVenta.RoundedPath(new Rectangle(18, y, 145, 65), 16))
            using (var b = new SolidBrush(ColorMetodBox))
            {
                g.FillPath(b, path);
                g.DrawString("Método de Pago:", new Font("Segoe UI", 8), Brushes.Gray, 30, y + 8);
                g.DrawString(_datos.MetodoPago, new Font("Segoe UI", 13, FontStyle.Bold),
                             new SolidBrush(ColorAccent), 30, y + 26);
            }

            var sfR = new StringFormat { Alignment = StringAlignment.Far };
            int tx = 220;

            g.DrawString("Subtotal:", new Font("Segoe UI", 9), Brushes.Black, new RectangleF(tx, y + 4, 200, 20), sfR);
            g.DrawString($"L. {_datos.Subtotal:N2}", new Font("Segoe UI", 9), Brushes.Black,
                         new RectangleF(tx + 205, y + 4, 120, 20), sfR);

            if (_datos.PorcentajeDesc > 0)
            {
                g.DrawString($"Descuento ({_datos.PorcentajeDesc:P0}):", new Font("Segoe UI", 9),
                             Brushes.Black, new RectangleF(tx, y + 26, 200, 20), sfR);
                g.DrawString($"-L. {_datos.Descuento:N1}", new Font("Segoe UI", 9), Brushes.Black,
                             new RectangleF(tx + 205, y + 26, 120, 20), sfR);
            }

            g.DrawString($"Impuesto ({_datos.PorcentajeImp:P0}):", new Font("Segoe UI", 9),
                         Brushes.Black, new RectangleF(tx, y + 48, 200, 20), sfR);
            g.DrawString($"L. {_datos.Impuesto:N2}", new Font("Segoe UI", 9), Brushes.Black,
                         new RectangleF(tx + 205, y + 48, 120, 20), sfR);

            g.DrawLine(new Pen(Color.FromArgb(180, 140, 180), 1), tx + 10, y + 70, w - 18, y + 70);
            y += 80;

            using (var path = FrmRegistroVenta.RoundedPath(new Rectangle(18, y, w - 36, 42), 14))
            using (var b = new SolidBrush(ColorTotalBox))
                g.FillPath(b, path);
            g.DrawString("Total a Pagar:", new Font("Segoe UI", 11), new SolidBrush(ColorAccent), 30, y + 10);
            g.DrawString($"L. {_datos.Total:N2}", new Font("Segoe UI", 13, FontStyle.Bold),
                         new SolidBrush(Color.FromArgb(40, 40, 60)),
                         new RectangleF(0, y + 8, w - 22, 26),
                         new StringFormat { Alignment = StringAlignment.Far });
            y += 60;

            g.DrawLine(new Pen(Color.Gray, 1), 170, y + 30, 400, y + 30);
            g.DrawString("Firma del cliente", new Font("Segoe UI", 8), Brushes.Gray,
                         new RectangleF(170, y + 34, 230, 18),
                         new StringFormat { Alignment = StringAlignment.Center });
            g.DrawString(_datos.Cliente, new Font("Segoe UI", 8, FontStyle.Italic), Brushes.Gray,
                         new RectangleF(170, y + 50, 230, 18),
                         new StringFormat { Alignment = StringAlignment.Center });
            y += 80;

            g.DrawString("¡Gracias por su preferencia!", new Font("Segoe UI", 10, FontStyle.Bold),
                         new SolidBrush(ColorAccent),
                         new RectangleF(0, y, w, 22),
                         new StringFormat { Alignment = StringAlignment.Center });
            g.DrawString($"Página 1 - 1\nFactura No.{_datos.NumeroFactura:D4}",
                         new Font("Segoe UI", 7), Brushes.Gray,
                         new RectangleF(0, y + 22, w - 18, 30),
                         new StringFormat { Alignment = StringAlignment.Far });
        }

        private void PintarFondoFloral(Graphics g, int w, int h)
        {
            Color[] cols = { Color.FromArgb(12, 210, 130, 160), Color.FromArgb(10, 230, 160, 180) };
            (int x, int y, int r)[] pts = { (50, 600, 50), (w - 50, 100, 45), (w - 30, h - 50, 55), (30, 150, 38) };
            foreach (var (fx, fy, fr) in pts)
                for (int a = 0; a < 5; a++)
                {
                    double ang = a * 72 * Math.PI / 180;
                    int px = (int)(fx + Math.Cos(ang) * fr); int py = (int)(fy + Math.Sin(ang) * fr); int pr = fr / 2 + 2;
                    using (var b = new SolidBrush(cols[a % cols.Length])) g.FillEllipse(b, px - pr, py - pr, pr * 2, pr * 2);
                }
        }

        
        private void PreparePrint()
        {
            _printDoc = new PrintDocument();
            _printDoc.PrintPage += PrintDoc_PrintPage;
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            e.Graphics.SmoothingMode     = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            var hojaTemp = new Panel { Size = new Size(570, 730) };
            var bmp = new System.Drawing.Bitmap(570, 730);
            hojaTemp.DrawToBitmap(bmp, new Rectangle(0, 0, 570, 730));
            Hoja_Paint(sender, new PaintEventArgs(e.Graphics, e.PageBounds));
        }

        public void ImprimirDirecto()
        {
            using (var ppd = new PrintPreviewDialog { Document = _printDoc, Width = 700, Height = 900 })
                ppd.ShowDialog(this);
        }

        private Button CrearBoton(string texto, Color bg, Color fg, int w, int h)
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
                using (var path = FrmRegistroVenta.RoundedPath(btn.ClientRectangle, 14))
                {
                    btn.Region = new Region(path);
                    using (var b = new SolidBrush(btn.BackColor)) e.Graphics.FillPath(b, path);
                }
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    e.Graphics.DrawString(btn.Text, btn.Font, new SolidBrush(btn.ForeColor), btn.ClientRectangle, sf);
            };
            return btn;
        }

        private void FrmFactura_Load(object sender, EventArgs e)
        {

        }
    }
}
