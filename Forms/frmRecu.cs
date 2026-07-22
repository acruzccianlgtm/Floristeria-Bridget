using FloristLogin;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Text;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks;
using System.Windows.Forms;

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
            login.Show();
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

            string query =
            @"SELECT COUNT(*)
            FROM empleado
            WHERE correo = @correo";



            using (SqlConnection conexion = new SqlConnection(conexionString))
            {
                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@correo", correoUsuario);

                try
                {
                    conexion.Open();
                    int existe = (int)cmd.ExecuteScalar();

                    if (existe > 0)
                    {
                        Random rand = new Random();
                        string codigoGenerado = rand.Next(100000, 999999).ToString();

                        if (EnviarCorreo(correoUsuario, codigoGenerado))
                        {
                            MessageBox.Show("Código enviado con éxito. Serás redirigido.");

                            frmRecu2 frm2 = new frmRecu2(correoUsuario, codigoGenerado);
                            frm2.Show();

                            this.Close(); 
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
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("api-key", 
                        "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");

                    var datos = new
                    {
                        sender = new
                        {
                            name = "Floristería Bridget",
                            email = "alexfabianvalladareslanza964@gmail.com"
                        },
                        to = new[]
                        {
                    new { email = correoDestino }
                },
                        subject = "Código de recuperación",
                        htmlContent =
                        "<h2>Recuperación de contraseña</h2>" +
                        "<p>Su código de verificación es:</p>" +
                        "<h1>" + codigo + "</h1>"
                    };

                    string json = JsonConvert.SerializeObject(datos);

                    HttpContent contenido =
                        new StringContent(json, Encoding.UTF8, "application/json");

                    HttpResponseMessage respuesta =
                        client.PostAsync(
                            "https://api.brevo.com/v3/smtp/email",
                            contenido).Result;

                    if (respuesta.IsSuccessStatusCode)
                        return true;

                    MessageBox.Show(respuesta.Content.ReadAsStringAsync().Result);
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        private void frmRecu_Load(object sender, EventArgs e)
        {

        }
    }
}
