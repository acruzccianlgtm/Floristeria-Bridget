using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace FloristeriaBridget.Forms
{
    public partial class FrmVentasDiarias : Form
    {
        private readonly string conexionString =
            @"Data Source=localhost;" +
            @"Initial Catalog=floristeria2;" +
            @"User ID=sa;" +
            @"Password=232007;" +
            @"MultipleActiveResultSets=True;";
        public FrmVentasDiarias()
        {
            InitializeComponent();
        }

        private void btnMenuPrincipal_Click(object sender, EventArgs e)
        {
            frmVentas menu = new frmVentas();
            menu.Show();
            this.Close();
        }

        private void CargarVentas(string busqueda = "")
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
                CAST((df.Cantidad * p.precio_unitario) * 0.15 AS DECIMAL(10,2)) AS [ISV (15%)],
                CAST((df.Cantidad * p.precio_unitario) * 1.15 AS DECIMAL(10,2)) AS [Total],
                f.metodo_pago AS [Pago]
                FROM Factura f
                INNER JOIN Cliente c
                ON f.id_cliente = c.id_cliente
                INNER JOIN Detalle_Factura df
                ON f.num_factura = df.NumFactura
                INNER JOIN Producto p
                ON df.IdProducto = p.id_producto
                WHERE 1=1";

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                query += @"
             AND (
            CAST(f.num_factura AS VARCHAR(20)) LIKE @Busqueda
            OR c.nombre LIKE @Busqueda
            OR p.nombre_producto LIKE @Busqueda
            OR f.metodo_pago LIKE @Busqueda
              OR CONVERT(VARCHAR(10), f.fecha_factura, 103) LIKE @Busqueda
              )";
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

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvVentasDia.DataSource = dt;

                    dgvVentasDia.AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarVentas(txtBuscar.Text.Trim());
        }

        private void FrmVentasDiarias_Load_1(object sender, EventArgs e)
        {
            CargarVentas();
        }
    }//ultima llave
}
