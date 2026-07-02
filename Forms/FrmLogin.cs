using FloristeriaBridget.Forms;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FloristLogin
{
    public partial class FrmLogin : Form
    {

        private readonly Color ColorPanel = Color.FromArgb(210, 160, 205);
        private readonly Color ColorInput = Color.FromArgb(175, 100, 145);
        private readonly Color ColorBoton = Color.FromArgb(175, 100, 145);
        private readonly Color ColorBotonHover = Color.FromArgb(150, 75, 120);


        private Panel pnlMain;
        private Label lblLogo, lblNombre, lblTagline;
        private Label lblTitulo, lblLinea;
        private Label lblUsuario, lblContrasena, lblError;
        private RoundedTextBox txtUsuario, txtContrasena;
        private Button btnOjo;
        private CheckBox chkRecordar;
        private LinkLabel lnkOlvide;
        private RoundedButton btnLogin;

        private bool _mostrarPass = false;


        private const string _connStr =
    @"Data Source=localhost;" +
    @"Initial Catalog=floristeria2;" +
    @"User ID=sa;" +
    @"Password=232007;" +
    @"MultipleActiveResultSets=True;" +
    @"Connect Timeout=5;";

        public FrmLogin()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.ResizeRedraw, true);
            this.UpdateStyles();

            ConfigurarForm();
            ConstruirUI();
        }

        private void ConfigurarForm()
        {
            Text = "Floristería Bridget – Login";
            Size = new Size(820, 480);
            MinimumSize = new Size(820, 480);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(230, 180, 220);
        }

        private void ConstruirUI()
        {
            pnlMain = new Panel
            {
                Size = new Size(760, 400),
                Location = new Point(30, 40),
                BackColor = ColorPanel
            };
            SetDoubleBuffered(pnlMain);
            pnlMain.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = RoundedPath(((Panel)s).ClientRectangle, 28))
                    ((Panel)s).Region = new Region(path);
            };
            Controls.Add(pnlMain);

            var pnlLeft = new Panel { Size = new Size(300, 400), Location = Point.Empty, BackColor = Color.Transparent };
            SetDoubleBuffered(pnlLeft);
            pnlMain.Controls.Add(pnlLeft);

            lblLogo = new Label
            {
                Text = "🌸",
                Font = new Font("Segoe UI Emoji", 34),
                Size = new Size(88, 88),
                Location = new Point(106, 48),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.White
            };
            lblLogo.Paint += (s, e) =>
            {
                var lbl = (Label)s;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var r = lbl.ClientRectangle; r.Inflate(-1, -1);
                using (var b = new SolidBrush(Color.White)) e.Graphics.FillEllipse(b, r);
                using (var path = new GraphicsPath()) { path.AddEllipse(r); lbl.Region = new Region(path); }
                e.Graphics.DrawString(lbl.Text, lbl.Font, new SolidBrush(Color.FromArgb(220, 80, 130)), r,
                    new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
            };
            pnlLeft.Controls.Add(lblLogo);

            lblNombre = new Label
            {
                Text = "FLORISTERÍA\nBRIDGET",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Size = new Size(280, 80),
                Location = new Point(10, 152),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlLeft.Controls.Add(lblNombre);

            lblTagline = new Label
            {
                Text = "Hacemos que tus\nsentimientos florezcan",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(240, 210, 235),
                BackColor = Color.Transparent,
                Size = new Size(280, 55),
                Location = new Point(10, 238),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlLeft.Controls.Add(lblTagline);

            var pnlRight = new Panel { Size = new Size(460, 400), Location = new Point(300, 0), BackColor = Color.Transparent };
            SetDoubleBuffered(pnlRight);
            pnlMain.Controls.Add(pnlRight);

            lblTitulo = new Label
            {
                Text = "Inicia sesión para\ncontinuar",
                Font = new Font("Segoe UI", 15),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Size = new Size(380, 65),
                Location = new Point(40, 22),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlRight.Controls.Add(lblTitulo);

            lblLinea = new Label
            {
                BorderStyle = BorderStyle.Fixed3D,
                Size = new Size(340, 2),
                Location = new Point(60, 90),
                BackColor = Color.White
            };
            pnlRight.Controls.Add(lblLinea);

            AddLabel(pnlRight, "Usuario", 60, 105, out lblUsuario);
            txtUsuario = AddInput(pnlRight, 60, 125, false);

            AddLabel(pnlRight, "Contraseña", 60, 172, out lblContrasena);
            txtContrasena = AddInput(pnlRight, 60, 192, true);

            btnOjo = new Button
            {
                Text = "👁",
                Font = new Font("Segoe UI Emoji", 11),
                Size = new Size(32, 26),
                Location = new Point(362, 196),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btnOjo.FlatAppearance.BorderSize = 0;
            btnOjo.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnOjo.Click += (s, e) =>
            {
                _mostrarPass = !_mostrarPass;
                txtContrasena.PasswordChar = _mostrarPass ? '\0' : '●';
                btnOjo.Text = _mostrarPass ? "🙈" : "👁";
            };
            pnlRight.Controls.Add(btnOjo);

            /*chkRecordar = new CheckBox
            {
                Text      = "Recordarme",
                Font      = new Font("Segoe UI", 9),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Location  = new Point(60, 241),
                AutoSize  = true,
                Cursor    = Cursors.Hand
            };
            pnlRight.Controls.Add(chkRecordar);*/

            lnkOlvide = new LinkLabel
            {
                Text = "¿Olvidaste tu contraseña?",
                Font = new Font("Segoe UI", 9),
                LinkColor = Color.White,
                ActiveLinkColor = Color.FromArgb(255, 220, 240),
                VisitedLinkColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(240, 241),
                Cursor = Cursors.Hand
            };

            frmRecu recu = new frmRecu();
            lnkOlvide.LinkClicked += (s, e) => recu.Show();
            pnlRight.Controls.Add(lnkOlvide);

            lblError = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                ForeColor = Color.FromArgb(255, 200, 100),
                BackColor = Color.Transparent,
                Size = new Size(340, 20),
                Location = new Point(60, 269),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlRight.Controls.Add(lblError);

            btnLogin = new RoundedButton
            {
                Text = "Iniciar Sesión",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Size = new Size(200, 42),
                Location = new Point(120, 296),
                BackColor = ColorBoton,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = ColorBotonHover;
            btnLogin.Click += BtnLogin_Click;
            pnlRight.Controls.Add(btnLogin);

            AcceptButton = btnLogin;
        }

        private void AddLabel(Panel parent, string text, int x, int y, out Label lbl)
        {
            lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(x, y)
            };
            parent.Controls.Add(lbl);
        }

        private void FrmLogin_Load(object sender, EventArgs e) { }

        private RoundedTextBox AddInput(Panel parent, int x, int y, bool esPassword)
        {
            var txt = new RoundedTextBox
            {
                Size = new Size(340, 34),
                Location = new Point(x, y),
                BackColor = ColorInput,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.None
            };
            if (esPassword) txt.PasswordChar = '●';
            parent.Controls.Add(txt);
            return txt;
        }

        private static void SetDoubleBuffered(Control c)
        {
            typeof(Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(c, true, null);
        }


        private void BtnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = "";

            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                lblError.Text = "Por favor ingresa tu usuario o correo.";
                txtUsuario.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                lblError.Text = "Por favor ingresa tu contraseña.";
                txtContrasena.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connStr))
                {
                    conn.Open();

                    const string sql =
                     @"SELECT contrasena_hash, activo
                        FROM   empleado
                        WHERE  usuario = @usuario";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@usuario", System.Data.SqlDbType.VarChar, 50)
                           .Value = txtUsuario.Text.Trim();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                lblError.Text = "Usuario o contraseña incorrectos.";
                                return;
                            }

                            string hashGuardado = reader["contrasena_hash"] == DBNull.Value
                                ? null : reader["contrasena_hash"].ToString();
                            bool activo = reader["activo"] != DBNull.Value && Convert.ToBoolean(reader["activo"]);

                            if (hashGuardado == null)
                            {
                                lblError.Text = "Usuario o contraseña incorrectos.";
                                return;
                            }

                            string hashIngresado = FloristeriaBridget.Helpers.Seguridad.HashPassword(txtContrasena.Text);

                           
                            bool pareceHash = hashGuardado.Length == 64 &&
                                System.Text.RegularExpressions.Regex.IsMatch(hashGuardado, "^[0-9a-fA-F]{64}$");

                            bool coincide = pareceHash
                                ? hashIngresado == hashGuardado
                                : txtContrasena.Text == hashGuardado;

                            if (!coincide)
                            {
                                lblError.Text = "Usuario o contraseña incorrectos.";
                                return;
                            }

                            if (!activo)
                            {
                                lblError.Text = "Este usuario está desactivado. Contacta al administrador.";
                                return;
                            }
                            if (!pareceHash)
                            {
                                using (SqlCommand cmdMigrar = new SqlCommand(
                                    "UPDATE empleado SET contrasena_hash = @hash WHERE usuario = @usuario", conn))
                                {
                                    cmdMigrar.Parameters.AddWithValue("@hash", hashIngresado);
                                    cmdMigrar.Parameters.Add("@usuario", System.Data.SqlDbType.VarChar, 50)
                                        .Value = txtUsuario.Text.Trim();
                                    cmdMigrar.ExecuteNonQuery();
                                }
                            }

                            this.DialogResult = DialogResult.OK;
                            this.Hide();
                        }
                    }
                }
            }
            catch (SqlException)
            {
                lblError.Text = "No se pudo conectar. Verifica que SQL Server esté activo.";


            }
            catch (Exception)
            {
                lblError.Text = "Error inesperado. Contacta al administrador.";
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (var brush = new LinearGradientBrush(
                       new Point(0, 0),
                       new Point(ClientSize.Width, ClientSize.Height),
                       Color.FromArgb(235, 175, 210),
                       Color.FromArgb(210, 145, 195)))
                e.Graphics.FillRectangle(brush, ClientRectangle);

            PintarFlores(e.Graphics);
        }

        private void PintarFlores(Graphics g)
        {
            Color[] c =
            {
                Color.FromArgb(60, 255, 182, 193),
                Color.FromArgb(55, 255, 105, 180),
                Color.FromArgb(45, 255, 255, 255),
                Color.FromArgb(40, 255, 140, 100),
                Color.FromArgb(50, 220, 120, 180)
            };
            (int x, int y, int r, int ci)[] flores =
            {
                (18,  18, 26, 0),(68,   6, 18, 2),(732, 10, 24, 1),(782, 28, 17, 3),
                ( 6, 422, 21, 1),(52, 432, 28, 4),(752,412, 19, 0),(792,442, 24, 2),
                ( 6, 200, 17, 3),(796,200, 21, 1),(400,  5, 14, 4),(400,457, 17, 0),
            };
            foreach (var (fx, fy, fr, ci) in flores)
            {
                using (var b = new SolidBrush(c[ci]))
                    g.FillEllipse(b, fx - fr, fy - fr, fr * 2, fr * 2);
                for (int a = 0; a < 5; a++)
                {
                    double ang = a * 72 * Math.PI / 180;
                    int px = (int)(fx + Math.Cos(ang) * fr * 1.5);
                    int py = (int)(fy + Math.Sin(ang) * fr * 1.5);
                    int pr = fr / 2 + 2;
                    using (var b = new SolidBrush(c[(ci + 1) % c.Length]))
                        g.FillEllipse(b, px - pr, py - pr, pr * 2, pr * 2);
                }
            }
        }

        public static GraphicsPath RoundedPath(Rectangle b, int r)
        {
            int d = r * 2;
            var p = new GraphicsPath();
            p.AddArc(b.X, b.Y, d, d, 180, 90);
            p.AddArc(b.Right - d, b.Y, d, d, 270, 90);
            p.AddArc(b.Right - d, b.Bottom - d, d, d, 0, 90);
            p.AddArc(b.X, b.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

  
    public class RoundedTextBox : TextBox
    {
        public RoundedTextBox()
        {
            BorderStyle = BorderStyle.None;
            Multiline = true;
            Height = 34;
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == 0x000F)
            {
                using (var g = Graphics.FromHwnd(Handle))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    var r = ClientRectangle; r.Inflate(-1, -1);
                    using (var path = FrmLogin.RoundedPath(r, 10))
                        Region = new Region(path);
                }
            }
        }
    }

   
    public class RoundedButton : Button
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var r = ClientRectangle; r.Inflate(-1, -1);
            using (var path = FrmLogin.RoundedPath(r, 20))
            {
                Region = new Region(path);
                using (var b = new SolidBrush(BackColor))
                    e.Graphics.FillPath(b, path);
            }
            using (var sf = new StringFormat
            { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                e.Graphics.DrawString(Text, Font, new SolidBrush(ForeColor), ClientRectangle, sf);
        }
    }
}