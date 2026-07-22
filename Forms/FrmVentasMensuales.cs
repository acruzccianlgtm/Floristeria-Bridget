using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FloristeriaBridget.Forms 
{ 
    public partial class FrmVentasMensuales : Form
    {
        private readonly string conexionString =
            @"Data Source=localhost;" +
            @"Initial Catalog=floristeria2;" +
            @"User ID=sa;" +
            @"Password=232007;" +
            @"MultipleActiveResultSets=True;";

        public FrmVentasMensuales()
        {
            InitializeComponent(); 
        }

        private void FrmVentasMensuales_Load(object sender, EventArgs e)
        {
          
        }

        private void LlenarCombosFecha()
        {
            cmbMes.Items.Clear();
            cmbMes.Items.AddRange(new string[] { "Todos", "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre" });
            cmbMes.SelectedIndex = 0; 

            cmbAnio.Items.Clear();
            cmbAnio.Items.Add("Todos");
            cmbAnio.Items.Add("2024");
            cmbAnio.Items.Add("2025");
            cmbAnio.Items.Add("2026");
            cmbAnio.SelectedIndex = 0; // "Todos" por defecto
        }

        private void CargarVentasMensuales(string busqueda = "")
        {
            string query = @"
                SELECT 
                    f.num_factura AS [No. Factura],
                    f.fecha_factura AS [Fecha],
                    c.nombre AS [Cliente],
                    p.nombre_producto AS [Producto],
                    df.Cantidad AS [Cantidad],
                    p.precio_unitario AS [Precio Unitario],
                    (df.Cantidad * p.precio_unitario) AS [Subtotal],
                    CAST(((df.Cantidad * p.precio_unitario) * 0.15) AS DECIMAL(10,2)) AS [ISV (15%)],
                    CAST(((df.Cantidad * p.precio_unitario) * 1.15) AS DECIMAL(10,2)) AS [Total Mención],
                    f.metodo_pago AS [Pago]
                FROM [dbo].[Factura] f
                INNER JOIN [dbo].[Cliente] c ON f.id_cliente = c.id_cliente
                INNER JOIN [dbo].[Detalle_Factura] df ON f.num_factura = df.NumFactura
                INNER JOIN [dbo].[Producto] p ON df.IdProducto = p.id_producto
                WHERE 1=1";

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                query += @"
        AND (
            CAST(f.num_factura AS VARCHAR(20)) LIKE @Busqueda
            OR c.nombre LIKE @Busqueda
            OR f.metodo_pago LIKE @Busqueda
        )";
            }

            if (cmbMes.SelectedIndex > 0)
            {
                query += " AND MONTH(f.fecha_factura) = @Mes";
            }

            if (cmbAnio.SelectedItem != null && cmbAnio.SelectedItem.ToString() != "Todos")
            {
                query += " AND YEAR(f.fecha_factura) = @Anio";
            }

            query += " ORDER BY f.fecha_factura DESC";

            using (SqlConnection cn = new SqlConnection(conexionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, cn))
                {
                    if (!string.IsNullOrWhiteSpace(busqueda))
                    {
                        cmd.Parameters.AddWithValue("@Busqueda", "%" + busqueda + "%");
                    }
                    if (cmbMes.SelectedIndex > 0)
                    {
                        cmd.Parameters.AddWithValue("@Mes", cmbMes.SelectedIndex); 
                    }
                    if (cmbAnio.SelectedItem != null && cmbAnio.SelectedItem.ToString() != "Todos")
                    {
                        cmd.Parameters.AddWithValue("@Anio", int.Parse(cmbAnio.SelectedItem.ToString()));
                    }


                    try
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvVentasMes.DataSource = dt;
                        dgvVentasMes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al cargar ventas mensuales: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void cmbMes_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarVentasMensuales(txtBuscar.Text.Trim());
        }

        private void cmbAnio_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarVentasMensuales(txtBuscar.Text.Trim());
        }

        private void btnMenuPrincipal_Click(object sender, EventArgs e)
        {
            frmVentas menu = new frmVentas();
            menu.Show();
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FrmVentasMensuales_Load_1(object sender, EventArgs e)
        {
            LlenarCombosFecha();
            CargarVentasMensuales();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarVentasMensuales(txtBuscar.Text.Trim());
        }
    }
}
