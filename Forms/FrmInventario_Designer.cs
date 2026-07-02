namespace FloristeriaBridget.Forms
{
    partial class FrmInventario
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader        = new System.Windows.Forms.Panel();
            this.lblSubtitulo     = new System.Windows.Forms.Label();
            this.lblTitulo        = new System.Windows.Forms.Label();
            this.picLogo          = new System.Windows.Forms.PictureBox();
            this.btnMenuPrincipal = new System.Windows.Forms.Button();
            this.btnAgregarProd   = new System.Windows.Forms.Button();
            this.pnlFiltros       = new System.Windows.Forms.Panel();
            this.cmbCategoria     = new System.Windows.Forms.ComboBox();
            this.lblFiltroCategoria = new System.Windows.Forms.Label();
            this.txtBuscar        = new System.Windows.Forms.TextBox();
            this.lblBuscar        = new System.Windows.Forms.Label();
            this.picSearch        = new System.Windows.Forms.PictureBox();
            this.dgvInventario    = new System.Windows.Forms.DataGridView();
            this.pnlFooter        = new System.Windows.Forms.Panel();
            this.btnDescargarPDF  = new System.Windows.Forms.Button();
            this.btnImprimir      = new System.Windows.Forms.Button();
            this.btnSiguiente     = new System.Windows.Forms.Button();
            this.btnAtras         = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventario)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();

            // ──────────────────────────────────────────────────────────
            // pnlHeader
            // ──────────────────────────────────────────────────────────
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(183, 110, 172);
            this.pnlHeader.Controls.Add(this.lblSubtitulo);
            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Controls.Add(this.picLogo);
            this.pnlHeader.Controls.Add(this.btnMenuPrincipal);
            this.pnlHeader.Controls.Add(this.btnAgregarProd);
            this.pnlHeader.Dock     = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name     = "pnlHeader";
            this.pnlHeader.Size     = new System.Drawing.Size(820, 65);
            this.pnlHeader.TabIndex = 2;

            // lblSubtitulo
            this.lblSubtitulo.AutoSize  = true;
            this.lblSubtitulo.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblSubtitulo.Location  = new System.Drawing.Point(62, 36);
            this.lblSubtitulo.Name      = "lblSubtitulo";
            this.lblSubtitulo.TabIndex  = 0;
            this.lblSubtitulo.Text      = "Reporte de Inventario";

            // lblTitulo
            this.lblTitulo.AutoSize  = true;
            this.lblTitulo.Font      = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location  = new System.Drawing.Point(60, 10);
            this.lblTitulo.Name      = "lblTitulo";
            this.lblTitulo.TabIndex  = 1;
            this.lblTitulo.Text      = "Floristería Bridget";

            // picLogo
            this.picLogo.Location = new System.Drawing.Point(10, 9);
            this.picLogo.Name     = "picLogo";
            this.picLogo.Size     = new System.Drawing.Size(43, 43);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 2;
            this.picLogo.TabStop  = false;

            // btnMenuPrincipal
            this.btnMenuPrincipal.BackColor                    = System.Drawing.Color.FromArgb(220, 80, 150);
            this.btnMenuPrincipal.Cursor                       = System.Windows.Forms.Cursors.Hand;
            this.btnMenuPrincipal.FlatAppearance.BorderSize    = 0;
            this.btnMenuPrincipal.FlatStyle                    = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuPrincipal.Font                         = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnMenuPrincipal.ForeColor                    = System.Drawing.Color.White;
            this.btnMenuPrincipal.Location                     = new System.Drawing.Point(702, 19);
            this.btnMenuPrincipal.Name                         = "btnMenuPrincipal";
            this.btnMenuPrincipal.Size                         = new System.Drawing.Size(103, 28);
            this.btnMenuPrincipal.TabIndex                     = 3;
            this.btnMenuPrincipal.Text                         = "Menú principal";
            this.btnMenuPrincipal.UseVisualStyleBackColor      = false;
            this.btnMenuPrincipal.Click                       += new System.EventHandler(this.btnMenuPrincipal_Click);

            // btnAgregarProd
            this.btnAgregarProd.BackColor                   = System.Drawing.Color.White;
            this.btnAgregarProd.Cursor                      = System.Windows.Forms.Cursors.Hand;
            this.btnAgregarProd.FlatAppearance.BorderSize   = 0;
            this.btnAgregarProd.FlatStyle                   = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarProd.Font                        = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAgregarProd.ForeColor                   = System.Drawing.Color.FromArgb(183, 110, 172);
            this.btnAgregarProd.Location                    = new System.Drawing.Point(572, 19);
            this.btnAgregarProd.Name                        = "btnAgregarProd";
            this.btnAgregarProd.Size                        = new System.Drawing.Size(120, 28);
            this.btnAgregarProd.TabIndex                    = 4;
            this.btnAgregarProd.Text                        = "+ Agregar";
            this.btnAgregarProd.UseVisualStyleBackColor     = false;
            this.btnAgregarProd.Click                      += new System.EventHandler(this.btnAgregarProd_Click);

            // ──────────────────────────────────────────────────────────
            // pnlFiltros
            // ──────────────────────────────────────────────────────────
            this.pnlFiltros.BackColor = System.Drawing.Color.FromArgb(245, 235, 245);
            this.pnlFiltros.Controls.Add(this.cmbCategoria);
            this.pnlFiltros.Controls.Add(this.lblFiltroCategoria);
            this.pnlFiltros.Controls.Add(this.txtBuscar);
            this.pnlFiltros.Controls.Add(this.lblBuscar);
            this.pnlFiltros.Controls.Add(this.picSearch);
            this.pnlFiltros.Dock     = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltros.Location = new System.Drawing.Point(0, 65);
            this.pnlFiltros.Name     = "pnlFiltros";
            this.pnlFiltros.Size     = new System.Drawing.Size(820, 60);
            this.pnlFiltros.TabIndex = 1;

            // lblBuscar
            this.lblBuscar.AutoSize  = true;
            this.lblBuscar.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBuscar.ForeColor = System.Drawing.Color.FromArgb(80, 40, 80);
            this.lblBuscar.Location  = new System.Drawing.Point(38, 10);
            this.lblBuscar.Name      = "lblBuscar";
            this.lblBuscar.TabIndex  = 3;
            this.lblBuscar.Text      = "Buscar Productos";

            // picSearch
            this.picSearch.Location = new System.Drawing.Point(14, 27);
            this.picSearch.Name     = "picSearch";
            this.picSearch.Size     = new System.Drawing.Size(20, 20);
            this.picSearch.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSearch.TabIndex = 2;
            this.picSearch.TabStop  = false;

            // txtBuscar
            this.txtBuscar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBuscar.Font        = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBuscar.Location    = new System.Drawing.Point(38, 27);
            this.txtBuscar.Name        = "txtBuscar";
            this.txtBuscar.Size        = new System.Drawing.Size(210, 22);
            this.txtBuscar.TabIndex    = 0;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);

            // lblFiltroCategoria
            this.lblFiltroCategoria.AutoSize  = true;
            this.lblFiltroCategoria.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFiltroCategoria.ForeColor = System.Drawing.Color.FromArgb(80, 40, 80);
            this.lblFiltroCategoria.Location  = new System.Drawing.Point(270, 10);
            this.lblFiltroCategoria.Name      = "lblFiltroCategoria";
            this.lblFiltroCategoria.TabIndex  = 4;
            this.lblFiltroCategoria.Text      = "Filtrar por Categoría";

            // cmbCategoria
            this.cmbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoria.Font          = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbCategoria.Location      = new System.Drawing.Point(270, 27);
            this.cmbCategoria.Name          = "cmbCategoria";
            this.cmbCategoria.Size          = new System.Drawing.Size(160, 24);
            this.cmbCategoria.TabIndex      = 1;
            this.cmbCategoria.SelectedIndexChanged += new System.EventHandler(this.cmbCategoria_SelectedIndexChanged);

            // ──────────────────────────────────────────────────────────
            // dgvInventario
            // ──────────────────────────────────────────────────────────
            //   Estilo de encabezado
            dataGridViewCellStyle1.Alignment          = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor          = System.Drawing.Color.FromArgb(93, 37, 106);
            dataGridViewCellStyle1.Font               = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor          = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(93, 37, 106);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode           = System.Windows.Forms.DataGridViewTriState.True;

            //   Estilo de celda normal
            dataGridViewCellStyle2.Alignment          = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor          = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font               = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor          = System.Drawing.Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(230, 200, 230);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode           = System.Windows.Forms.DataGridViewTriState.False;

            //   Estilo de fila alternada
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(250, 240, 250);

            this.dgvInventario.AllowUserToAddRows           = false;
            this.dgvInventario.AllowUserToDeleteRows        = false;
            this.dgvInventario.AllowUserToResizeRows        = false;
            this.dgvInventario.AutoSizeColumnsMode          = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInventario.BackgroundColor              = System.Drawing.Color.White;
            this.dgvInventario.BorderStyle                  = System.Windows.Forms.BorderStyle.None;
            this.dgvInventario.ColumnHeadersBorderStyle     = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvInventario.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvInventario.ColumnHeadersHeight          = 36;
            this.dgvInventario.ColumnHeadersHeightSizeMode  = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvInventario.DefaultCellStyle             = dataGridViewCellStyle2;
            this.dgvInventario.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvInventario.Dock                         = System.Windows.Forms.DockStyle.None;
            this.dgvInventario.EnableHeadersVisualStyles    = false;
            this.dgvInventario.Location                     = new System.Drawing.Point(8, 133);
            this.dgvInventario.MultiSelect                  = false;
            this.dgvInventario.Name                         = "dgvInventario";
            this.dgvInventario.ReadOnly                     = true;
            this.dgvInventario.RowHeadersVisible            = false;
            this.dgvInventario.RowTemplate.Height           = 32;
            this.dgvInventario.SelectionMode                = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInventario.Size                         = new System.Drawing.Size(804, 330);
            this.dgvInventario.TabIndex                     = 0;
            this.dgvInventario.CellContentClick            += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvInventario_CellContentClick);

            // ──────────────────────────────────────────────────────────
            // pnlFooter
            // ──────────────────────────────────────────────────────────
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(245, 235, 245);
            this.pnlFooter.Controls.Add(this.btnDescargarPDF);
            this.pnlFooter.Controls.Add(this.btnImprimir);
            this.pnlFooter.Controls.Add(this.btnSiguiente);
            this.pnlFooter.Controls.Add(this.btnAtras);
            this.pnlFooter.Dock     = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 473);
            this.pnlFooter.Name     = "pnlFooter";
            this.pnlFooter.Size     = new System.Drawing.Size(820, 48);
            this.pnlFooter.TabIndex = 3;

            // btnDescargarPDF
            this.btnDescargarPDF.BackColor               = System.Drawing.Color.FromArgb(140, 60, 130);
            this.btnDescargarPDF.Cursor                  = System.Windows.Forms.Cursors.Hand;
            this.btnDescargarPDF.FlatAppearance.BorderSize = 0;
            this.btnDescargarPDF.FlatStyle               = System.Windows.Forms.FlatStyle.Flat;
            this.btnDescargarPDF.Font                    = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDescargarPDF.ForeColor               = System.Drawing.Color.White;
            this.btnDescargarPDF.Location                = new System.Drawing.Point(530, 10);
            this.btnDescargarPDF.Name                    = "btnDescargarPDF";
            this.btnDescargarPDF.Size                    = new System.Drawing.Size(110, 28);
            this.btnDescargarPDF.TabIndex                = 0;
            this.btnDescargarPDF.Text                    = "Descargar PDF";
            this.btnDescargarPDF.UseVisualStyleBackColor = false;
            this.btnDescargarPDF.Click                  += new System.EventHandler(this.btnDescargarPDF_Click);

            // btnImprimir
            this.btnImprimir.BackColor               = System.Drawing.Color.FromArgb(183, 110, 172);
            this.btnImprimir.Cursor                  = System.Windows.Forms.Cursors.Hand;
            this.btnImprimir.FlatAppearance.BorderSize = 0;
            this.btnImprimir.FlatStyle               = System.Windows.Forms.FlatStyle.Flat;
            this.btnImprimir.Font                    = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnImprimir.ForeColor               = System.Drawing.Color.White;
            this.btnImprimir.Location                = new System.Drawing.Point(441, 10);
            this.btnImprimir.Name                    = "btnImprimir";
            this.btnImprimir.Size                    = new System.Drawing.Size(77, 28);
            this.btnImprimir.TabIndex                = 1;
            this.btnImprimir.Text                    = "Imprimir";
            this.btnImprimir.UseVisualStyleBackColor = false;
            this.btnImprimir.Click                  += new System.EventHandler(this.btnImprimir_Click);

            // btnSiguiente
            this.btnSiguiente.BackColor               = System.Drawing.Color.FromArgb(183, 110, 172);
            this.btnSiguiente.Cursor                  = System.Windows.Forms.Cursors.Hand;
            this.btnSiguiente.FlatAppearance.BorderSize = 0;
            this.btnSiguiente.FlatStyle               = System.Windows.Forms.FlatStyle.Flat;
            this.btnSiguiente.Font                    = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSiguiente.ForeColor               = System.Drawing.Color.White;
            this.btnSiguiente.Location                = new System.Drawing.Point(351, 10);
            this.btnSiguiente.Name                    = "btnSiguiente";
            this.btnSiguiente.Size                    = new System.Drawing.Size(77, 28);
            this.btnSiguiente.TabIndex                = 2;
            this.btnSiguiente.Text                    = "Siguiente";
            this.btnSiguiente.UseVisualStyleBackColor = false;
            this.btnSiguiente.Click                  += new System.EventHandler(this.btnSiguiente_Click);

            // btnAtras
            this.btnAtras.BackColor               = System.Drawing.Color.FromArgb(183, 110, 172);
            this.btnAtras.Cursor                  = System.Windows.Forms.Cursors.Hand;
            this.btnAtras.FlatAppearance.BorderSize = 0;
            this.btnAtras.FlatStyle               = System.Windows.Forms.FlatStyle.Flat;
            this.btnAtras.Font                    = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAtras.ForeColor               = System.Drawing.Color.White;
            this.btnAtras.Location                = new System.Drawing.Point(261, 10);
            this.btnAtras.Name                    = "btnAtras";
            this.btnAtras.Size                    = new System.Drawing.Size(77, 28);
            this.btnAtras.TabIndex                = 3;
            this.btnAtras.Text                    = "Atrás";
            this.btnAtras.UseVisualStyleBackColor = false;
            this.btnAtras.Click                  += new System.EventHandler(this.btnAtras_Click);

            // ──────────────────────────────────────────────────────────
            // FrmInventario (formulario raíz)
            // ──────────────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor           = System.Drawing.Color.White;
            this.ClientSize          = new System.Drawing.Size(820, 521);
            this.Controls.Add(this.dgvInventario);
            this.Controls.Add(this.pnlFiltros);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlFooter);
            this.MinimumSize     = new System.Drawing.Size(836, 560);
            this.Name            = "FrmInventario";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text            = "Floristería Bridget — Reporte de Inventario";

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventario)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        // ── Declaración de controles ───────────────────────────────────
        private System.Windows.Forms.Panel        pnlHeader;
        private System.Windows.Forms.Label        lblTitulo;
        private System.Windows.Forms.Label        lblSubtitulo;
        private System.Windows.Forms.PictureBox   picLogo;
        private System.Windows.Forms.Button       btnMenuPrincipal;
        private System.Windows.Forms.Button       btnAgregarProd;
        private System.Windows.Forms.Panel        pnlFiltros;
        private System.Windows.Forms.Label        lblBuscar;
        private System.Windows.Forms.PictureBox   picSearch;
        private System.Windows.Forms.TextBox      txtBuscar;
        private System.Windows.Forms.Label        lblFiltroCategoria;
        private System.Windows.Forms.ComboBox     cmbCategoria;
        private System.Windows.Forms.DataGridView dgvInventario;
        private System.Windows.Forms.Panel        pnlFooter;
        private System.Windows.Forms.Button       btnAtras;
        private System.Windows.Forms.Button       btnSiguiente;
        private System.Windows.Forms.Button       btnImprimir;
        private System.Windows.Forms.Button       btnDescargarPDF;
    }
}
