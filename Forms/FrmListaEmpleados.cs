using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace FloristeriaBridget.Forms
{
    public partial class FrmListaEmpleados : Form
    {
        private const string _connStr = "Server=localhost; Database=floristeria2; Integrated Security=True;";

        private DataTable _tablaCompleta;
        private DataTable _tablaFiltrada;
        private int _paginaActual = 0;
        private const int FilasPorPagina = 8;

        public FrmListaEmpleados()
        {
            InitializeComponent();
            this.Load += FrmListaEmpleados_Load;
        }

        private void FrmListaEmpleados_Load(object sender, EventArgs e)
        {
            EstilizarGrilla();
            dgvEmpleados.CellFormatting += dgvEmpleados_CellFormatting;
            CargarCargos();
            CargarEmpleados();
        }

       
        private void CargarCargos()
        {
            DataTable dt = new DataTable();
            string query = "SELECT DISTINCT cargo FROM empleado WHERE cargo IS NOT NULL ORDER BY cargo";

            using (SqlConnection conexion = new SqlConnection(_connStr))
            using (SqlCommand comando = new SqlCommand(query, conexion))
            using (SqlDataAdapter adapter = new SqlDataAdapter(comando))
            {
                adapter.Fill(dt);
            }

            DataRow fila = dt.NewRow();
            fila["cargo"] = "Todos";
            dt.Rows.InsertAt(fila, 0);

            cmbCargo.DataSource = dt;
            cmbCargo.DisplayMember = "cargo";
            cmbCargo.ValueMember = "cargo";
            cmbCargo.SelectedIndex = 0;
        }

      
        private void CargarEmpleados()
        {
            _tablaCompleta = new DataTable();
            string query =
                "SELECT id_empleado, nombre, apellido, identidad, telefono, correo, direccion, " +
                "fecha_nacimiento, fecha_ingreso, cargo, activo, usuario " +
                "FROM empleado " +
                "ORDER BY id_empleado";

            using (SqlConnection conexion = new SqlConnection(_connStr))
            using (SqlCommand comando = new SqlCommand(query, conexion))
            using (SqlDataAdapter adapter = new SqlDataAdapter(comando))
            {
                adapter.Fill(_tablaCompleta);
            }

            _tablaFiltrada = _tablaCompleta;
            _paginaActual = 0;
            MostrarPagina();
        }


        private void MostrarPagina()
        {
            if (_tablaFiltrada == null || _tablaFiltrada.Rows.Count == 0)
            {
                dgvEmpleados.DataSource = null;
                btnAtras.Enabled = false;
                btnSiguiente.Enabled = false;
                return;
            }

            int inicio = _paginaActual * FilasPorPagina;
            int totalFilas = _tablaFiltrada.Rows.Count;
            int fin = Math.Min(inicio + FilasPorPagina, totalFilas);

            DataTable pagina = _tablaFiltrada.Clone();
            for (int i = inicio; i < fin; i++)
                pagina.ImportRow(_tablaFiltrada.Rows[i]);

            if (dgvEmpleados.Columns.Contains("colEditar"))
                dgvEmpleados.Columns.Remove("colEditar");
            if (dgvEmpleados.Columns.Contains("colEstado"))
                dgvEmpleados.Columns.Remove("colEstado");

            dgvEmpleados.DataSource = pagina;
            ConfigurarColumnas();

            btnAtras.Enabled = _paginaActual > 0;
            btnSiguiente.Enabled = fin < totalFilas;
        }
        private void ConfigurarColumnas()
        {
            if (dgvEmpleados.Columns.Count == 0) return;

            if (dgvEmpleados.Columns.Contains("id_empleado"))
                dgvEmpleados.Columns["id_empleado"].Visible = false;

            
            if (dgvEmpleados.Columns.Contains("activo"))
                dgvEmpleados.Columns["activo"].Visible = false;

            SetHeader("nombre", "Nombre");
            SetHeader("apellido", "Apellido");
            SetHeader("identidad", "Identidad");
            SetHeader("telefono", "Teléfono");
            SetHeader("correo", "Correo Electrónico");
            SetHeader("direccion", "Dirección");
            SetHeader("fecha_nacimiento", "F. Nacimiento");
            SetHeader("fecha_ingreso", "Fecha Ingreso");
            SetHeader("cargo", "Cargo");
            SetHeader("usuario", "Usuario");

            if (dgvEmpleados.Columns.Contains("fecha_nacimiento"))
                dgvEmpleados.Columns["fecha_nacimiento"].DefaultCellStyle.Format = "d/MM/yyyy";
            if (dgvEmpleados.Columns.Contains("fecha_ingreso"))
                dgvEmpleados.Columns["fecha_ingreso"].DefaultCellStyle.Format = "d/MM/yyyy";

            foreach (string col in new[] { "identidad", "telefono", "fecha_nacimiento", "fecha_ingreso", "usuario" })
                if (dgvEmpleados.Columns.Contains(col))
                    dgvEmpleados.Columns[col].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            AgregarColumnaAcciones();
        }

        private void SetHeader(string nombre, string encabezado)
        {
            if (dgvEmpleados.Columns.Contains(nombre))
                dgvEmpleados.Columns[nombre].HeaderText = encabezado;
        }

        private void AgregarColumnaAcciones()
        {
            if (dgvEmpleados.Columns.Contains("colEditar")) return;

            DataGridViewButtonColumn btnEditar = new DataGridViewButtonColumn
            {
                Name = "colEditar",
                HeaderText = "Acciones",
                Text = " Editar",
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat,
                Width = 80
            };
            btnEditar.DefaultCellStyle.BackColor = Color.FromArgb(100, 180, 100);
            btnEditar.DefaultCellStyle.ForeColor = Color.White;
            btnEditar.DefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);

            DataGridViewButtonColumn btnEstado = new DataGridViewButtonColumn
            {
                Name = "colEstado",
                HeaderText = "Estado",
                UseColumnTextForButtonValue = false,
                FlatStyle = FlatStyle.Flat,
                Width = 100
            };
            btnEstado.DefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnEstado.DefaultCellStyle.ForeColor = Color.White;

            dgvEmpleados.Columns.Add(btnEditar);
            dgvEmpleados.Columns.Add(btnEstado);

            int total = dgvEmpleados.Columns.Count;
            dgvEmpleados.Columns["colEditar"].DisplayIndex = total - 2;
            dgvEmpleados.Columns["colEstado"].DisplayIndex = total - 1;
        }

        
        private void dgvEmpleados_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvEmpleados.Columns[e.ColumnIndex].Name != "colEstado") return;

            DataTable pagina = dgvEmpleados.DataSource as DataTable;
            if (pagina == null || !pagina.Columns.Contains("activo")) return;

            bool activo = pagina.Rows[e.RowIndex]["activo"] != DBNull.Value &&
                          Convert.ToBoolean(pagina.Rows[e.RowIndex]["activo"]);

            if (!(dgvEmpleados.Rows[e.RowIndex].Cells[e.ColumnIndex] is DataGridViewButtonCell celda)) return;

            if (activo)
            {
                e.Value = " Desactivar";
                celda.Style.BackColor = Color.FromArgb(220, 70, 70);
            }
            else
            {
                e.Value = " Reactivar";
                celda.Style.BackColor = Color.FromArgb(100, 180, 100);
            }
            e.FormattingApplied = true;

           
            if (dgvEmpleados.Columns.Contains("colEditar") &&
                dgvEmpleados.Rows[e.RowIndex].Cells["colEditar"] is DataGridViewButtonCell celdaEditar)
            {
                celdaEditar.Style.BackColor = activo ? Color.FromArgb(100, 180, 100) : Color.FromArgb(190, 190, 190);
                celdaEditar.Style.ForeColor = activo ? Color.White : Color.FromArgb(230, 230, 230);
            }
        }

        private void EstilizarGrilla()
        {
            dgvEmpleados.AllowUserToAddRows = false;
            dgvEmpleados.RowHeadersVisible = false;
            dgvEmpleados.ClearSelection();
            dgvEmpleados.EnableHeadersVisualStyles = false;

            dgvEmpleados.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(183, 110, 172);
            dgvEmpleados.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvEmpleados.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvEmpleados.ColumnHeadersHeight = 35;

            dgvEmpleados.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            dgvEmpleados.DefaultCellStyle.ForeColor = Color.FromArgb(30, 30, 30);
            dgvEmpleados.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 220, 235);
            dgvEmpleados.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgvEmpleados.GridColor = Color.FromArgb(220, 200, 220);
            dgvEmpleados.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvEmpleados.RowTemplate.Height = 28;
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltros();
        }

        private void cmbCargo_SelectedIndexChanged(object sender, EventArgs e)
        {
            AplicarFiltros();
        }

   
        private void AplicarFiltros()
        {
            if (_tablaCompleta == null) return;

            string texto = txtBuscar.Text.Trim().Replace("'", "''").ToLower();
            string cargoSel = cmbCargo.SelectedValue?.ToString() ?? "Todos";

            DataView vista = _tablaCompleta.DefaultView;
            string filtro = "";

            if (!string.IsNullOrEmpty(texto))
                filtro += $"(nombre LIKE '%{texto}%' OR apellido LIKE '%{texto}%' OR identidad LIKE '%{texto}%')";

            if (cargoSel != "Todos")
            {
                if (filtro != "") filtro += " AND ";
                filtro += $"cargo = '{cargoSel.Replace("'", "''")}'";
            }

            vista.RowFilter = filtro;
            _tablaFiltrada = vista.ToTable();
            _paginaActual = 0;
            MostrarPagina();
        }

        private void dgvEmpleados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataTable pagina = dgvEmpleados.DataSource as DataTable;
            if (pagina == null) return;

            int idEmpleado = Convert.ToInt32(pagina.Rows[e.RowIndex]["id_empleado"]);
            string columna = dgvEmpleados.Columns[e.ColumnIndex].Name;

            bool activo = pagina.Rows[e.RowIndex]["activo"] != DBNull.Value &&
                          Convert.ToBoolean(pagina.Rows[e.RowIndex]["activo"]);

            if (columna == "colEditar")
            {
                if (!activo)
                {
                    MessageBox.Show("No se puede editar un empleado desactivado. Reactívalo primero.",
                        "Empleado inactivo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                AbrirFormularioEdicion(idEmpleado);
            }
            else if (columna == "colEstado")
                CambiarEstadoEmpleado(idEmpleado);
        }

        private void AbrirFormularioEdicion(int idEmpleado)
        {
            using (FrmEditarEmpleado frm = new FrmEditarEmpleado(idEmpleado))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                    CargarEmpleados();
            }
        }

      
        private void CambiarEstadoEmpleado(int idEmpleado)
        {
            DataTable pagina = dgvEmpleados.DataSource as DataTable;
            DataRow filaEmpleado = pagina?.AsEnumerable()
                .FirstOrDefault(f => Convert.ToInt32(f["id_empleado"]) == idEmpleado);

            bool activoActual = filaEmpleado != null && filaEmpleado["activo"] != DBNull.Value &&
                                 Convert.ToBoolean(filaEmpleado["activo"]);

            string accion = activoActual ? "desactivar" : "reactivar";

            DialogResult r = MessageBox.Show(
                $"¿Está seguro de que desea {accion} este empleado?",
                "Confirmar cambio de estado",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (r != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conexion = new SqlConnection(_connStr))
                {
                    conexion.Open();

                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE empleado SET activo = @activo WHERE id_empleado = @id", conexion))
                    {
                        cmd.Parameters.AddWithValue("@activo", !activoActual);
                        cmd.Parameters.AddWithValue("@id", idEmpleado);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    activoActual ? "Empleado desactivado correctamente." : "Empleado reactivado correctamente.",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarEmpleados();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cambiar el estado: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevoEmpleado_Click(object sender, EventArgs e)
        {
            using (FrmRegistrarEmpleado frm = new FrmRegistrarEmpleado())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                    CargarEmpleados();
            }
        }

        private void btnAtras_Click(object sender, EventArgs e)
        {
            if (_paginaActual > 0)
            {
                _paginaActual--;
                MostrarPagina();
            }
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            if (_tablaFiltrada == null) return;

            int totalPaginas = (int)Math.Ceiling((double)_tablaFiltrada.Rows.Count / FilasPorPagina);
            if (_paginaActual < totalPaginas - 1)
            {
                _paginaActual++;
                MostrarPagina();
            }
        }

        private void btnMenuPrincipal_Click(object sender, EventArgs e)
        {
            frmMenu menu = new frmMenu();
            menu.ShowDialog();
            this.Close();
        }

    

        private void FrmListaEmpleados_Load_1(object sender, EventArgs e)
        {

        }

        private void FrmListaEmpleados_Load_2(object sender, EventArgs e)
        {

        }

   
        private void FrmListaEmpleados_Load_3(object sender, EventArgs e)
        {

        }
    }
}