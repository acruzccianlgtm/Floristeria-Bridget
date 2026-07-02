using System;
using System.Data;
using System.Data.SqlClient;

namespace FloristeriaBridget.Classes
{
    public class ProductoDAL
    {
        private readonly ConexionDB db = new ConexionDB();

        private const string QueryBase = @"
            SELECT
                p.id_producto,
                p.nombre_producto,
                c.categoria_nom          AS categoria,
                c.id_categoria,
                p.stock,
                p.precio_unitario,
                p.precio_histo,
                p.fecha_ingreso,
                p.cantidad,
                ISNULL(p.activo, 1)      AS activo,
                ISNULL(p.id_proveedor, 0) AS id_proveedor,
                ISNULL(pr.nombre_proveedor, 'Sin proveedor') AS proveedor
            FROM  Producto p
            INNER JOIN categoria c   ON p.idcategoria    = c.id_categoria
            LEFT  JOIN Proveedor pr  ON pr.id_proveedor  = p.id_proveedor";

        public DataTable ObtenerTodos()
        {
            return db.EjecutarConsulta(QueryBase + " ORDER BY p.id_producto");
        }

        public DataTable ObtenerPorId(int idProducto)
        {
            string query = QueryBase + " WHERE p.id_producto = @id";
            return db.EjecutarConsulta(query,
                new[] { new SqlParameter("@id", idProducto) });
        }

        public DataTable BuscarPorNombreOProveedor(string texto)
        {
            string query = QueryBase + @"
                WHERE p.nombre_producto   LIKE @texto
                   OR pr.nombre_proveedor LIKE @texto
                ORDER BY p.id_producto";
            return db.EjecutarConsulta(query,
                new[] { new SqlParameter("@texto", $"%{texto}%") });
        }

        public DataTable FiltrarPorCategoria(int idCategoria)
        {
            string query = QueryBase + @"
                WHERE c.id_categoria = @idCategoria
                ORDER BY p.id_producto";
            return db.EjecutarConsulta(query,
                new[] { new SqlParameter("@idCategoria", idCategoria) });
        }

        public bool Insertar(Producto p)
        {
            string query = @"
                INSERT INTO Producto
                    (id_producto, nombre_producto, idcategoria, id_proveedor,
                     stock, precio_unitario, precio_histo, fecha_ingreso, cantidad, activo)
                VALUES
                    (@id, @nombre, @idcat, @idprov,
                     @stock, @precio, @precioHisto, @fecha, @cantidad, 1)";

            SqlParameter[] pars = {
                new SqlParameter("@id",          p.IdProducto),
                new SqlParameter("@nombre",      p.NombreProducto),
                new SqlParameter("@idcat",       p.IdCategoria),
                new SqlParameter("@idprov",      p.IdProveedor),
                new SqlParameter("@stock",       p.Stock),
                new SqlParameter("@precio",      p.PrecioUnitario),
                new SqlParameter("@precioHisto", p.PrecioHistorico),
                new SqlParameter("@fecha",       p.FechaIngreso),
                new SqlParameter("@cantidad",    p.Cantidad)
            };
            return db.EjecutarComando(query, pars) > 0;
        }

        public bool Actualizar(Producto p)
        {
            string query = @"
                UPDATE Producto SET
                    nombre_producto = @nombre,
                    idcategoria     = @idcat,
                    id_proveedor    = @idprov,
                    stock           = @stock,
                    precio_unitario = @precio,
                    precio_histo    = @precioHisto,
                    fecha_ingreso   = @fecha,
                    cantidad        = @cantidad
                WHERE id_producto = @id";

            SqlParameter[] pars = {
                new SqlParameter("@nombre",      p.NombreProducto),
                new SqlParameter("@idcat",       p.IdCategoria),
                new SqlParameter("@idprov",      p.IdProveedor),
                new SqlParameter("@stock",       p.Stock),
                new SqlParameter("@precio",      p.PrecioUnitario),
                new SqlParameter("@precioHisto", p.PrecioHistorico),
                new SqlParameter("@fecha",       p.FechaIngreso),
                new SqlParameter("@cantidad",    p.Cantidad),
                new SqlParameter("@id",          p.IdProducto)
            };
            return db.EjecutarComando(query, pars) > 0;
        }

        public bool CambiarEstado(int idProducto, bool nuevoEstado)
        {
            string query = "UPDATE Producto SET activo = @activo WHERE id_producto = @id";
            SqlParameter[] pars = {
                new SqlParameter("@activo", nuevoEstado ? 1 : 0),
                new SqlParameter("@id",     idProducto)
            };
            return db.EjecutarComando(query, pars) > 0;
        }

        public DataTable ObtenerCategorias()
        {
            return db.EjecutarConsulta(
                "SELECT id_categoria, categoria_nom FROM categoria ORDER BY categoria_nom");
        }

        public DataTable ObtenerProveedores()
        {
            return db.EjecutarConsulta(
                "SELECT id_proveedor, nombre_proveedor FROM Proveedor ORDER BY nombre_proveedor");
        }

        public int ObtenerSiguienteId()
        {
            DataTable dt = db.EjecutarConsulta(
                "SELECT ISNULL(MAX(id_producto), 0) + 1 AS siguiente FROM Producto");
            return dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0]["siguiente"]) : 1;
        }
    }
}
