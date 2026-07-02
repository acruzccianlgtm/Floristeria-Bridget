using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using FloristeriaBridget.Helpers;

namespace FloristeriaBridget.Forms
{
    public partial class FrmEditarEmpleado : Form
    {
        private const string _connStr = "Server=localhost; Database=floristeria2; Integrated Security=True;";

        private readonly int _idEmpleado;

        public FrmEditarEmpleado(int idEmpleado)
        {
            InitializeComponent();
            _idEmpleado = idEmpleado;
            this.Load += FrmEditarEmpleado_Load;
        }

        private void FrmEditarEmpleado_Load(object sender, EventArgs e)
        {
            CargarEmpleado();
        }

       
        private void CargarEmpleado()
        {
            string query =
                "SELECT nombre, apellido, identidad, telefono, correo, direccion, " +
                "fecha_nacimiento, fecha_ingreso, cargo, usuario " +
                "FROM empleado WHERE id_empleado = @id";

            using (SqlConnection conexion = new SqlConnection(_connStr))
            using (SqlCommand cmd = new SqlCommand(query, conexion))
            {
                cmd.Parameters.AddWithValue("@id", _idEmpleado);
                conexion.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        MessageBox.Show("No se encontró el empleado seleccionado.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.DialogResult = DialogResult.Cancel;
                        this.Close();
                        return;
                    }

                    txtNombre.Text = reader["nombre"].ToString();
                    txtApellido.Text = reader["apellido"].ToString();
                    txtIdentidad.Text = reader["identidad"].ToString();
                    txtTelefono.Text = reader["telefono"].ToString();
                    txtCorreo.Text = reader["correo"].ToString();
                    txtDireccion.Text = reader["direccion"].ToString();

                    if (reader["fecha_nacimiento"] != DBNull.Value)
                        dtpFechaNacimiento.Value = Convert.ToDateTime(reader["fecha_nacimiento"]);
                    if (reader["fecha_ingreso"] != DBNull.Value)
                        dtpFechaIngreso.Value = Convert.ToDateTime(reader["fecha_ingreso"]);

                    if (cmbCargo.Items.Contains(reader["cargo"].ToString()))
                        cmbCargo.SelectedItem = reader["cargo"].ToString();

                    txtUsuario.Text = reader["usuario"] == DBNull.Value ? "" : reader["usuario"].ToString();
                }
            }

            txtContrasena.Text = "";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                bool cambiaContrasena = !string.IsNullOrWhiteSpace(txtContrasena.Text);

                string query = cambiaContrasena
                    ? "UPDATE empleado SET nombre = @nombre, apellido = @apellido, identidad = @identidad, " +
                      "telefono = @telefono, correo = @correo, direccion = @direccion, " +
                      "fecha_nacimiento = @fechaNacimiento, fecha_ingreso = @fechaIngreso, cargo = @cargo, " +
                      "usuario = @usuario, contrasena_hash = @contrasenaHash WHERE id_empleado = @id"
                    : "UPDATE empleado SET nombre = @nombre, apellido = @apellido, identidad = @identidad, " +
                      "telefono = @telefono, correo = @correo, direccion = @direccion, " +
                      "fecha_nacimiento = @fechaNacimiento, fecha_ingreso = @fechaIngreso, cargo = @cargo, " +
                      "usuario = @usuario WHERE id_empleado = @id";

                using (SqlConnection conexion = new SqlConnection(_connStr))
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
                    if (cambiaContrasena)
                        cmd.Parameters.AddWithValue("@contrasenaHash", Seguridad.HashPassword(txtContrasena.Text));
                    cmd.Parameters.AddWithValue("@id", _idEmpleado);

                    conexion.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Empleado actualizado correctamente.", "Éxito",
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
                MessageBox.Show($"Error al actualizar el empleado: {ex.Message}", "Error",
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
                string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios (excepto la contraseña, si no deseas cambiarla).",
                    "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtContrasena.Text) && txtContrasena.Text.Length < 6)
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
        

        private void FrmEditarEmpleado_Load_1(object sender, EventArgs e)
        {

        }


        private void FrmEditarEmpleado_Load_2(object sender, EventArgs e)
        {

        }
    }
}
