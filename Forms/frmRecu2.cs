using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace FloristeriaBridget.Forms
{

    public partial class frmRecu2 : Form
    {
        private string correoUsuario;
        private string codigoCorrecto;
        public frmRecu2(string correo, string codigo)
        {
            InitializeComponent();
            this.correoUsuario = correo;
            this.codigoCorrecto = codigo;
        }

        private void frmRecu2_Load(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string codigoIngresado = txtcod.Text.Trim();
            string nuevaContra = txtpass.Text.Trim();

            // 1. Validar que el código sea correcto
            if (codigoIngresado != codigoCorrecto)
            {
                MessageBox.Show("El código de verificación es incorrecto. Inténtalo de nuevo.");
                return;
            }

            // 2. Validar que la nueva contraseña no esté vacía
            if (string.IsNullOrEmpty(nuevaContra))
            {
                MessageBox.Show("Por favor, ingresa la nueva contraseña.");
                return;
            }

            // 3. Actualizar la contraseña en la base de datos SQL
            string conexionString = "Tu_Cadena_De_Conexion_Aqui";
            string query = "UPDATE Usuarios SET Contrasena = @NuevaContrasena WHERE Correo = @Correo";

            using (SqlConnection conexion = new SqlConnection(conexionString))
            {
                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@NuevaContrasena", nuevaContra); // Tip: Si usas encriptación, encriptala aquí
                cmd.Parameters.AddWithValue("@Correo", correoUsuario);

                try
                {
                    conexion.Open();
                    int filasAfectadas = cmd.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        MessageBox.Show("¡Contraseña actualizada con éxito! Ya puedes iniciar sesión.");

                        // Aquí puedes redirigir al Login original si lo deseas
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo actualizar la contraseña.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al actualizar: " + ex.Message);
                }
            }
        }
    }
}
