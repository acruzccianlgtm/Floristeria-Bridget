using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace FloristeriaBridget.Classes
{
 
    public class ConexionDB
    {
        private static readonly string servidor    = "localhost"; 
        private static readonly string baseDatos   = "floristeria2";
        private static readonly string usuario     = "";         
        private static readonly string contrasena  = "";         
        private static readonly bool   windowsAuth = true;         

        private SqlConnection conexion;

    
        public static string CadenaConexion
        {
            get
            {
                if (windowsAuth)
                    return $"Server={servidor};Database={baseDatos};Integrated Security=True;";
                else
                    return $"Server={servidor};Database={baseDatos};User Id={usuario};Password={contrasena};";
            }
        }

        public SqlConnection AbrirConexion()
        {
            try
            {
                conexion = new SqlConnection(CadenaConexion);
                if (conexion.State == ConnectionState.Closed)
                    conexion.Open();
                return conexion;
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Error al conectar a la base de datos:\n{ex.Message}",
                                "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public void CerrarConexion()
        {
            if (conexion != null && conexion.State == ConnectionState.Open)
                conexion.Close();
        }

        public DataTable EjecutarConsulta(string query, SqlParameter[] parametros = null)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(CadenaConexion))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parametros != null)
                            cmd.Parameters.AddRange(parametros);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                            da.Fill(dt);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Error al ejecutar consulta:\n{ex.Message}",
                                "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        public int EjecutarComando(string query, SqlParameter[] parametros = null)
        {
            int filasAfectadas = 0;
            try
            {
                using (SqlConnection conn = new SqlConnection(CadenaConexion))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parametros != null)
                            cmd.Parameters.AddRange(parametros);

                        filasAfectadas = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Error al ejecutar comando:\n{ex.Message}",
                                "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return filasAfectadas;
        }

        public static bool ProbarConexion()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(CadenaConexion))
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
