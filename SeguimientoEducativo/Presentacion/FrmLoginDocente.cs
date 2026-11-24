using System;
using System.Drawing;
using System.Windows.Forms;
using MySqlConnector;
using SeguimientoEducativo;

namespace SeguiminrioEducativo.Presentacion
{
    /// <summary>
    /// Pantalla de inicio de sesión del docente que entra al sistema.
    /// Solicita ID docente, Nombre y Contraseña, validándose contra la
    /// base de datos (tabla usuario).
    /// </summary>
    public class FrmLoginDocente : Form
    {
        static readonly Color Navy = Styles.Hex("#0F2A52");
        static readonly Color Fondo = Styles.Hex("#F4F6FA");
        static readonly Color Gris = Styles.Hex("#4B5563");
        static readonly Color Azul = Styles.Hex("#1D4ED8");
        static readonly Color GrisClaro = Styles.Hex("#E5E7EB");

        public int IdDocente { get; private set; }
        public string NombreDocente { get; private set; }

        TextBox _txtId, _txtNombre, _txtPassword;
        Button _btnIngresar;

        public FrmLoginDocente()
        {
            Text = "Iniciar sesión - Docente - Seguiminrio Educativo";
            Size = new Size(460, 350);
            MinimumSize = new Size(420, 310);
            StartPosition = FormStartPosition.CenterScreen;
            Font = Styles.F("Segoe UI", 10F);
            BackColor = Fondo;
            MaximizeBox = false;

            Controls.Add(Encabezado());

            Controls.Add(Etiqueta("ID docente", 20, 118));
            Controls.Add(_txtId = new TextBox
            {
                Text = "", Left = 190, Top = 113, Width = 200,
                BackColor = GrisClaro
            });

            Controls.Add(Etiqueta("Nombre", 20, 168));
            Controls.Add(_txtNombre = new TextBox
            {
                Text = "", Left = 190, Top = 163, Width = 200,
                BackColor = GrisClaro
            });

            Controls.Add(Etiqueta("Contraseña", 20, 218));
            Controls.Add(_txtPassword = new TextBox
            {
                Text = "", Left = 190, Top = 213, Width = 200,
                BackColor = GrisClaro, PasswordChar = '*',
                UseSystemPasswordChar = false
            });

            var btn = new Button
            {
                Text = "Ingresar", Dock = DockStyle.Bottom,
                Height = 42, FlatStyle = FlatStyle.Flat,
                BackColor = Azul, ForeColor = Color.White,
                Font = Styles.F("Segoe UI Semibold", 10.5F),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor =
                Styles.Hex("#1D66B3");
            btn.Click += (s, e) => Ingresar();
            AcceptButton = btn;
            _btnIngresar = btn;
            Controls.Add(btn);

            PrefilarDesdeBD();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _btnIngresar.Focus();
        }

        void PrefilarDesdeBD()
        {
            try
            {
                using (var conn = Conexion.Abrir())
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand())
                    {
                        cmd.Connection = conn;
                        cmd.CommandText =
                            "SELECT id_usuario, nombre, apellido, contrasena " +
                            "FROM usuario ORDER BY id_usuario LIMIT 1";
                        using var dr = cmd.ExecuteReader();
                        if (dr.Read())
                        {
                            IdDocente = Convert.ToInt32(dr["id_usuario"]);
                            _txtId.Text = IdDocente.ToString();
                            _txtNombre.Text =
                                (dr["nombre"] + " " + dr["apellido"]).ToString();
                            _txtPassword.Text = dr["contrasena"].ToString();
                        }
                    }
                }
            }
            catch { /* si falla la BD, dejar los campos vacíos */ }
        }

        void Ingresar()
        {
            string idStr = _txtId.Text.Trim();
            string password = _txtPassword.Text.Trim();
            if (string.IsNullOrEmpty(idStr))
            {
                MessageBox.Show("Ingrese el ID docente.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(idStr, out int id))
            {
                MessageBox.Show("El ID docente debe ser numérico.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Ingrese la contraseña.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = Conexion.Abrir())
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand())
                    {
                        cmd.Connection = conn;
                        cmd.CommandText =
                            "SELECT id_usuario, nombre, apellido FROM usuario " +
                            "WHERE id_usuario = @id AND contrasena = @password";
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@password", password);
                        using var dr = cmd.ExecuteReader();
                        if (!dr.Read())
                        {
                            MessageBox.Show(
                                "ID o contraseña inválidos.",
                                Text, MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                            return;
                        }
                        IdDocente = id;
                        NombreDocente =
                            (dr["nombre"] + " " + dr["apellido"]).ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo conectar a la base de datos:\n" + ex.Message,
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        Panel Encabezado()
        {
            var p = new Panel { Dock = DockStyle.Top, Height = 84,
                                BackColor = Navy };
            p.Controls.Add(Etiqueta("Iniciar sesión", "Segoe UI Semibold",
                                    18F, Color.White, 24, 14));
            p.Controls.Add(Etiqueta("Seguiminrio Educativo", "Segoe UI",
                                    9F, Styles.Hex("#B8C4DA"), 24, 48));
            return p;
        }

        Label Etiqueta(string texto, string fuente, float tamano,
                       Color color, int x, int y)
        {
            return new Label
            {
                Text = texto, Font = Styles.F(fuente, tamano),
                ForeColor = color, AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(x, y)
            };
        }

        Label Etiqueta(string texto, int x, int y)
        {
            return new Label
            {
                Text = texto, Font = Styles.F("Segoe UI", 10F),
                ForeColor = Gris, AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(x, y)
            };
        }
    }
}
