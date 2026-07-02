using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using FloristeriaBridget.Helpers;

namespace FloristeriaBridget.Forms
{
    public partial class FrmRegistrarEmpleado : Form
    {
        private const string _connStr = "Server=localhost; Database=floristeria2; Integrated Security=True;";

        public FrmRegistrarEmpleado()
        {
            InitializeComponent();
            dtpFechaNacimiento.Value = DateTime.Today;
            dtpFechaIngreso.Value = DateTime.Today;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                using (SqlConnection conexion = new SqlConnection(_connStr))
                {
                    conexion.Open();
                    string query =
                        "INSERT INTO empleado (nombre, apellido, identidad, telefono, correo, direccion, " +
                        "fecha_nacimiento, fecha_ingreso, cargo, estado, usuario, contrasena_hash, activo) " +
                        "VALUES (@nombre, @apellido, @identidad, @telefono, @correo, @direccion, " +
                        "@fechaNacimiento, @fechaIngreso, @cargo, 1, @usuario, @contrasenaHash, 1)";

                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@apellido", txtApellido.Text.Trim());
                        cmd.Parameters.AddWithValue("@identidad", txtIdentidad.Text.Trim());
                        cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text.Trim());
                        cmd.Parameters.AddWithValue("@correo", txtCorreo.Text.Trim());
                        cmd.Parameters.AddWithValue("@direccion", txtDireccion.Text.Trim());
                        cmd.Parameters.AddWithValue("@fechaNacimiento", dtpFechaNacimiento.Value.Date);
                        cmd.Parameters.AddWithValue("@fechaIngreso", dtpFechaIngreso.Value.Date);
                        cmd.Parameters.AddWithValue("@cargo", cmbCargo.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@usuario", txtUsuario.Text.Trim());
                        cmd.Parameters.AddWithValue("@contrasenaHash", Seguridad.HashPassword(txtContrasena.Text));
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Empleado registrado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 2627 || sqlEx.Number == 2601)
            {
                MessageBox.Show("Ese nombre de usuario ya está en uso. Elige otro.", "Usuario duplicado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar el empleado: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtIdentidad.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text) ||
                string.IsNullOrWhiteSpace(txtCorreo.Text) ||
                string.IsNullOrWhiteSpace(txtDireccion.Text) ||
                cmbCargo.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios.", "Datos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtContrasena.Text.Length < 6)
            {
                MessageBox.Show("La contraseña debe tener al menos 6 caracteres.", "Contraseña débil",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dtpFechaNacimiento.Value.Date >= DateTime.Today)
            {
                MessageBox.Show("La fecha de nacimiento no es válida.", "Datos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

    
        private void FrmRegistrarEmpleado_Load(object sender, EventArgs e)
        {

        }


        private void FrmRegistrarEmpleado_Load_1(object sender, EventArgs e)
        {

        }
    }
}
