using System;
using System.Data;
using System.Data.SqlClient;
using FloristeriaBridget.Forms;

namespace FloristeriaBridget.Classes
{
    public class OrdenCompraDAL
    {
        private readonly ConexionDB db = new ConexionDB();

        public DataTable ObtenerListado()
        {
            string query = @"
                SELECT
                    oc.id_orden_compra                     AS No,
                    oc.fecha_orden                          AS Fecha,
                    ISNULL(pr.nombre_proveedor, 'Sin proveedor') AS Proveedor,
                    ISNULL(STUFF((
                        SELECT ', ' + p2.nombre_producto
                        FROM Detalle_Orden_Compra d2
                        INNER JOIN Producto p2 ON p2.id_producto = d2.IdProducto
                        WHERE d2.id_orden_compra = oc.id_orden_compra
                        FOR XML PATH('')
                    ), 1, 2, ''), '') AS Producto,
                    ISNULL(SUM(d.Cantidad), 0)                        AS Cantidad,
                    ISNULL(SUM(d.Cantidad * p.precio_unitario), 0)    AS Total
                FROM Orden_Compra oc
                LEFT JOIN Proveedor pr           ON pr.id_proveedor = oc.id_proveedor
                LEFT JOIN Detalle_Orden_Compra d ON d.id_orden_compra = oc.id_orden_compra
                LEFT JOIN Producto p              ON p.id_producto = d.IdProducto
                GROUP BY oc.id_orden_compra, oc.fecha_orden, pr.nombre_proveedor
                ORDER BY oc.id_orden_compra DESC";

            return db.EjecutarConsulta(query);
        }

        public DataTable BuscarPorTexto(string texto)
        {
            DataTable dt = ObtenerListado();
            if (string.IsNullOrWhiteSpace(texto)) return dt;

            DataTable filtrada = dt.Clone();
            foreach (DataRow fila in dt.Rows)
            {
                string proveedor = fila["Proveedor"].ToString();
                string producto  = fila["Producto"].ToString();
                string no        = fila["No"].ToString();

                if (proveedor.IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    producto.IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    no.IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    filtrada.ImportRow(fila);
                }
            }
            return filtrada;
        }

        public DatosOrdenCompra ObtenerPorId(int idOrdenCompra)
        {
            string queryCab = @"
                SELECT oc.id_orden_compra, oc.fecha_orden, oc.fecha_entrega,
                       oc.idresponsable, e.nombre + ' ' + e.apellido AS responsable,
                       oc.id_proveedor, pr.nombre_proveedor
                FROM Orden_Compra oc
                LEFT JOIN empleado  e  ON e.id_empleado   = oc.idresponsable
                LEFT JOIN Proveedor pr ON pr.id_proveedor = oc.id_proveedor
                WHERE oc.id_orden_compra = @id";

            DataTable dtCab = db.EjecutarConsulta(queryCab,
                new[] { new SqlParameter("@id", idOrdenCompra) });

            if (dtCab.Rows.Count == 0) return null;
            DataRow c = dtCab.Rows[0];

            var orden = new DatosOrdenCompra
            {
                IdOrdenCompra = Convert.ToInt32(c["id_orden_compra"]),
                FechaOrden    = c["fecha_orden"]   == DBNull.Value ? DateTime.Today : Convert.ToDateTime(c["fecha_orden"]),
                FechaEntrega  = c["fecha_entrega"] == DBNull.Value ? DateTime.Today : Convert.ToDateTime(c["fecha_entrega"]),
                IdResponsable = c["idresponsable"] == DBNull.Value ? 0 : Convert.ToInt32(c["idresponsable"]),
                Responsable   = c["responsable"]?.ToString() ?? "",
                IdProveedor   = c["id_proveedor"]  == DBNull.Value ? 0 : Convert.ToInt32(c["id_proveedor"]),
                Proveedor     = c["nombre_proveedor"]?.ToString() ?? ""
            };

            string queryDet = @"
                SELECT d.IdProducto, p.nombre_producto, d.Cantidad, d.Unidad, p.precio_unitario
                FROM Detalle_Orden_Compra d
                INNER JOIN Producto p ON p.id_producto = d.IdProducto
                WHERE d.id_orden_compra = @id";

            DataTable dtDet = db.EjecutarConsulta(queryDet,
                new[] { new SqlParameter("@id", idOrdenCompra) });

            foreach (DataRow f in dtDet.Rows)
            {
                orden.Productos.Add(new FilaProductoOC
                {
                    IdProducto     = Convert.ToInt32(f["IdProducto"]),
                    Nombre         = f["nombre_producto"].ToString(),
                    Cantidad       = Convert.ToInt32(f["Cantidad"]),
                    Unidad         = f["Unidad"]?.ToString() ?? "Unidad",
                    PrecioUnitario = Convert.ToDecimal(f["precio_unitario"])
                });
            }

            return orden;
        }

        public DataTable ObtenerProveedores()
        {
            return db.EjecutarConsulta(
                "SELECT id_proveedor, nombre_proveedor FROM Proveedor ORDER BY nombre_proveedor");
        }

        public DataTable ObtenerResponsables()
        {
            return db.EjecutarConsulta(
                "SELECT id_empleado, (nombre + ' ' + apellido) AS nombre_completo FROM empleado ORDER BY nombre");
        }

        public DataTable ObtenerProductosPorProveedor(int idProveedor)
        {
            string query = @"
                SELECT p.id_producto, p.nombre_producto, p.precio_unitario
                FROM Producto p
                INNER JOIN Proveedor_product pp ON pp.IdProducto = p.id_producto
                WHERE pp.idprov = @idprov
                ORDER BY p.nombre_producto";

            DataTable dt = db.EjecutarConsulta(query,
                new[] { new SqlParameter("@idprov", idProveedor) });

            if (dt.Rows.Count == 0)
                dt = db.EjecutarConsulta(
                    "SELECT id_producto, nombre_producto, precio_unitario FROM Producto ORDER BY nombre_producto");

            return dt;
        }

        public int ObtenerSiguienteId()
        {
            DataTable dt = db.EjecutarConsulta(
                "SELECT ISNULL(MAX(id_orden_compra), 0) + 1 AS siguiente FROM Orden_Compra");
            return dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0]["siguiente"]) : 1;
        }

        public bool Insertar(DatosOrdenCompra orden)
        {
            using (SqlConnection cn = new SqlConnection(ConexionDB.CadenaConexion))
            {
                cn.Open();
                SqlTransaction tx = cn.BeginTransaction();
                try
                {
                    string queryCab = @"
                        INSERT INTO Orden_Compra
                            (id_orden_compra, fecha_orden, fecha_entrega, idresponsable, id_proveedor)
                        VALUES
                            (@id, @fechaOrden, @fechaEntrega, @idresp, @idprov)";

                    using (SqlCommand cmd = new SqlCommand(queryCab, cn, tx))
                    {
                        cmd.Parameters.AddWithValue("@id", orden.IdOrdenCompra);
                        cmd.Parameters.AddWithValue("@fechaOrden", orden.FechaOrden);
                        cmd.Parameters.AddWithValue("@fechaEntrega", orden.FechaEntrega);
                        cmd.Parameters.AddWithValue("@idresp", orden.IdResponsable);
                        cmd.Parameters.AddWithValue("@idprov", orden.IdProveedor);
                        cmd.ExecuteNonQuery();
                    }

                    string queryDet = @"
                        INSERT INTO Detalle_Orden_Compra (id_orden_compra, IdProducto, Cantidad, Unidad)
                        VALUES (@idOrden, @idProd, @cantidad, @unidad)";

                    foreach (var p in orden.Productos)
                    {
                        using (SqlCommand cmd = new SqlCommand(queryDet, cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@idOrden", orden.IdOrdenCompra);
                            cmd.Parameters.AddWithValue("@idProd", p.IdProducto);
                            cmd.Parameters.AddWithValue("@cantidad", p.Cantidad);
                            cmd.Parameters.AddWithValue("@unidad", p.Unidad);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    tx.Commit();
                    return true;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public bool ActualizarEstado(int idOrden, string estado, string notas)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(ConexionDB.CadenaConexion))
                {
                    cn.Open();
                    string sql = @"UPDATE Orden_Compra
                                   SET estado       = @estado,
                                       notas_pedido = @notas
                                   WHERE id_orden_compra = @id";

                    using (SqlCommand cmd = new SqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@estado", estado);
                        cmd.Parameters.AddWithValue("@notes", string.IsNullOrEmpty(notas) ? (object)DBNull.Value : notas);
                        cmd.Parameters.AddWithValue("@id", idOrden);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    "Error al actualizar estado:\n" + ex.Message,
                    "Error", System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
                return false;
            }
        }


        public bool Eliminar(int idOrdenCompra)
        {
            using (SqlConnection cn = new SqlConnection(ConexionDB.CadenaConexion))
            {
                cn.Open();
                SqlTransaction tx = cn.BeginTransaction();
                try
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Detalle_Orden_Compra WHERE id_orden_compra = @id", cn, tx))
                    {
                        cmd.Parameters.AddWithValue("@id", idOrdenCompra);
                        cmd.ExecuteNonQuery();
                    }

                    int filas;
                    using (SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Orden_Compra WHERE id_orden_compra = @id", cn, tx))
                    {
                        cmd.Parameters.AddWithValue("@id", idOrdenCompra);
                        filas = cmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                    return filas > 0;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }
    }
}
