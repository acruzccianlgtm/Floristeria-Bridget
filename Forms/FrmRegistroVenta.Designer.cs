namespace FloristeriaBridget.Forms
{
    partial class FrmRegistroVenta
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // FrmRegistroVenta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(940, 620);
            this.Name = "FrmRegistroVenta";
            this.Text = "Nueva Factura";
            this.Load += new System.EventHandler(this.FrmRegistroVenta_Load);
            this.ResumeLayout(false);

        }
    }
}
