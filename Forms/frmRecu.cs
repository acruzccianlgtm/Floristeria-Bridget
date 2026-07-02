using FloristLogin;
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
using System.Net;
using System.Net.Mail;

namespace FloristeriaBridget.Forms
{
    public partial class frmRecu : Form
    {

        public frmRecu()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmLogin login = new FrmLogin();
            login.ShowDialog();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string correoUsuario = txtCorreo.Text.Trim();

            if (string.IsNullOrEmpty(correoUsuario))
            {
                MessageBox.Show("Por favor, ingresa tu correo electrónico.");
                return;
            }

            string conexionString =
    "Server=localhost;Database=floristeria2;Trusted_Connection=True;";

            string query = "SELECT COUNT(*) FROM Usuarios WHERE Correo = @correo";

            

            using (SqlConnection conexion = new SqlConnection(conexionString))
            {
                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("correo", correoUsuario);

                try
                {
                    conexion.Open();
                    int existe = (int)cmd.ExecuteScalar();

                    if (existe > 0)
                    {
                        // 2. Si existe, generamos el código de 6 dígitos
                        Random rand = new Random();
                        string codigoGenerado = rand.Next(100000, 999999).ToString();

                        // 3. Enviamos el correo
                        if (EnviarCorreo(correoUsuario, codigoGenerado))
                        {
                            MessageBox.Show("Código enviado con éxito. Serás redirigido.");

                            // 4. PASO CLAVE: Abrimos el Formulario 2 enviándole los datos
                            frmRecu2 frm2 = new frmRecu2(correoUsuario, codigoGenerado);
                            frm2.Show();

                            this.Hide(); // Ocultamos este formulario
                        }
                    }
                    else
                    {
                        MessageBox.Show("El correo no está registrado en el sistema.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error de base de datos: " + ex.Message);
                }
            }
            }

        private bool EnviarCorreo(string correoDestino, string codigo)
        {
            try
            {
                MailMessage correo = new MailMessage();
                correo.From = new MailAddress("tu_correo@gmail.com", "Floristería");
                correo.To.Add(correoDestino);
                correo.Subject = "Código de Seguridad - Floristería";
                correo.Body = $"Tu código de verificación para cambiar la contraseña es: {codigo}";

                SmtpClient smtp = new SmtpClient("smtp.gmail.com");
                smtp.Port = 587;
                smtp.Credentials = new NetworkCredential("tu_correo@gmail.com", "tu_contraseña_de_aplicacion");
                smtp.EnableSsl = true;

                smtp.Send(correo);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al enviar el correo: " + ex.Message);
                return false;
            }
        }

        private void frmRecu_Load(object sender, EventArgs e)
        {

        }
    }
}
