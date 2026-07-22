using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Security.Cryptography;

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

            if (codigoIngresado != codigoCorrecto)
            {
                MessageBox.Show("Código incorrecto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(nuevaContra))
            {
                MessageBox.Show("Ingrese una contraseña válida.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string contrasenaEncriptada = EncriptarSHA256(nuevaContra);

            string conexionString =
                @"Data Source=localhost;" +
                @"Initial Catalog=floristeria2;" +
                @"User ID=sa;" +
                @"Password=232007;" +
                @"MultipleActiveResultSets=True;";

            string query = @"
                UPDATE empleado
                SET contrasena_hash = @NuevaContrasena
                WHERE correo = @Correo";

            using (SqlConnection cn = new SqlConnection(conexionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, cn))
                {
                    cmd.Parameters.Add("@NuevaContrasena", SqlDbType.VarChar, 64).Value = contrasenaEncriptada;
                    cmd.Parameters.Add("@Correo", SqlDbType.VarChar, 100).Value = correoUsuario;

                    try
                    {
                        cn.Open();
                        int filas = cmd.ExecuteNonQuery();

                        if (filas > 0)
                        {
                            MessageBox.Show("Contraseña actualizada correctamente.",
                                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("No se encontró ningún empleado con ese correo.",
                                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show($"Error de SQL Server ({ex.Number}): {ex.Message}",
                                        "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error inesperado: {ex.Message}",
                                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private string EncriptarSHA256(string texto)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(texto));
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    sb.Append(bytes[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }
}