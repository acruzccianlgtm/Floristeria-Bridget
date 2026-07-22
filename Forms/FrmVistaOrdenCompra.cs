using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace FloristeriaBridget.Forms
{
    public partial class FrmVistaOrdenCompra : Form
    {
        private readonly DatosOrdenCompra _orden;
        private readonly PrintDocument _printDoc = new PrintDocument();

        public FrmVistaOrdenCompra(DatosOrdenCompra orden)
        {
            InitializeComponent();
            _orden = orden;
            ConfigurarForm();
            ConstruirUI();
            _printDoc.PrintPage += PrintDoc_PrintPage;
        }

        private void ConfigurarForm()
        {
            Text            = "Vista previa – Orden de Compra";
            Size            = new Size(560, 680);
            StartPosition   = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox     = false;
            MinimizeBox     = false;
            BackColor       = Color.White;
        }

        private void ConstruirUI()
        {
            var pnlDoc = new Panel
            {
                Location  = new Point(20, 20),
                Size      = new Size(500, 540),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.Add(pnlDoc);

            int y = 20;
            pnlDoc.Controls.Add(new Label
            {
                Text = "Floristería Bridget",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(93, 26, 66),
                AutoSize = true,
                Location = new Point(20, y)
            });
            y += 32;
            pnlDoc.Controls.Add(new Label
            {
                Text = $"Orden de Compra No. {_orden.IdOrdenCompra:D4}",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, y)
            });
            y += 30;

            pnlDoc.Controls.Add(new Label
            {
                BorderStyle = BorderStyle.Fixed3D,
                Size = new Size(460, 2),
                Location = new Point(20, y),
                BackColor = Color.Gray
            });
            y += 15;

            AddDato(pnlDoc, "Proveedor:", _orden.Proveedor, ref y);
            AddDato(pnlDoc, "Responsable:", _orden.Responsable, ref y);
            AddDato(pnlDoc, "Fecha de orden:", _orden.FechaOrden.ToString("dd/MM/yyyy"), ref y);
            AddDato(pnlDoc, "Fecha de entrega:", _orden.FechaEntrega.ToString("dd/MM/yyyy"), ref y);

            y += 10;
            pnlDoc.Controls.Add(new Label
            {
                Text = "Productos solicitados",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, y)
            });
            y += 26;

            pnlDoc.Controls.Add(new Label { Text = "Producto", Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(20, y), AutoSize = true });
            pnlDoc.Controls.Add(new Label { Text = "Cant.", Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(280, y), AutoSize = true });
            pnlDoc.Controls.Add(new Label { Text = "Unidad", Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(340, y), AutoSize = true });
            pnlDoc.Controls.Add(new Label { Text = "Total", Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(420, y), AutoSize = true });
            y += 22;

            decimal total = 0;
            foreach (var p in _orden.Productos)
            {
                pnlDoc.Controls.Add(new Label { Text = p.Nombre, Font = new Font("Segoe UI", 9), Location = new Point(20, y), AutoSize = true, MaximumSize = new Size(250, 0) });
                pnlDoc.Controls.Add(new Label { Text = p.Cantidad.ToString(), Font = new Font("Segoe UI", 9), Location = new Point(280, y), AutoSize = true });
                pnlDoc.Controls.Add(new Label { Text = p.Unidad, Font = new Font("Segoe UI", 9), Location = new Point(340, y), AutoSize = true });
                pnlDoc.Controls.Add(new Label { Text = $"L. {p.Total:N2}", Font = new Font("Segoe UI", 9), Location = new Point(420, y), AutoSize = true });
                total += p.Total;
                y += 22;
            }

            y += 10;
            pnlDoc.Controls.Add(new Label
            {
                BorderStyle = BorderStyle.Fixed3D,
                Size = new Size(460, 2),
                Location = new Point(20, y),
                BackColor = Color.Gray
            });
            y += 12;

            pnlDoc.Controls.Add(new Label
            {
                Text = $"Total estimado: L. {total:N2}",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(300, y)
            });

            var btnImprimir = new Button
            {
                Text = "🖨 Imprimir",
                Size = new Size(140, 36),
                Location = new Point(190, 575),
                BackColor = Color.FromArgb(122, 156, 77),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnImprimir.FlatAppearance.BorderSize = 0;
            btnImprimir.Click += (s, e) =>
            {
                using (var preview = new PrintPreviewDialog { Document = _printDoc, Width = 700, Height = 700 })
                    preview.ShowDialog(this);
            };
            Controls.Add(btnImprimir);

            var btnCerrar = new Button
            {
                Text = "Cerrar",
                Size = new Size(100, 36),
                Location = new Point(340, 575),
                BackColor = Color.FromArgb(200, 200, 200),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.Click += (s, e) => Close();
            Controls.Add(btnCerrar);
        }

        private void AddDato(Panel pnl, string etiqueta, string valor, ref int y)
        {
            pnl.Controls.Add(new Label { Text = etiqueta, Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(20, y), AutoSize = true });
            pnl.Controls.Add(new Label { Text = valor, Font = new Font("Segoe UI", 9), Location = new Point(160, y), AutoSize = true });
            y += 22;
        }

        // Dibuja la misma información en la página de impresión (vista previa nativa de Windows)
        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            var g = e.Graphics;
            var fontTitulo = new Font("Segoe UI", 16, FontStyle.Bold);
            var fontNormal = new Font("Segoe UI", 10);
            var fontBold   = new Font("Segoe UI", 10, FontStyle.Bold);

            int y = 40;
            g.DrawString("Floristería Bridget", fontTitulo, Brushes.Black, 40, y); y += 32;
            g.DrawString($"Orden de Compra No. {_orden.IdOrdenCompra:D4}", fontBold, Brushes.Black, 40, y); y += 30;
            g.DrawString($"Proveedor: {_orden.Proveedor}", fontNormal, Brushes.Black, 40, y); y += 22;
            g.DrawString($"Responsable: {_orden.Responsable}", fontNormal, Brushes.Black, 40, y); y += 22;
            g.DrawString($"Fecha de orden: {_orden.FechaOrden:dd/MM/yyyy}", fontNormal, Brushes.Black, 40, y); y += 22;
            g.DrawString($"Fecha de entrega: {_orden.FechaEntrega:dd/MM/yyyy}", fontNormal, Brushes.Black, 40, y); y += 30;

            g.DrawString("Producto", fontBold, Brushes.Black, 40, y);
            g.DrawString("Cant.", fontBold, Brushes.Black, 300, y);
            g.DrawString("Unidad", fontBold, Brushes.Black, 370, y);
            g.DrawString("Total", fontBold, Brushes.Black, 460, y);
            y += 24;

            decimal total = 0;
            foreach (var p in _orden.Productos)
            {
                g.DrawString(p.Nombre, fontNormal, Brushes.Black, 40, y);
                g.DrawString(p.Cantidad.ToString(), fontNormal, Brushes.Black, 300, y);
                g.DrawString(p.Unidad, fontNormal, Brushes.Black, 370, y);
                g.DrawString($"L. {p.Total:N2}", fontNormal, Brushes.Black, 460, y);
                total += p.Total;
                y += 22;
            }

            y += 15;
            g.DrawString($"Total estimado: L. {total:N2}", fontBold, Brushes.Black, 300, y);
        }
    }
}
