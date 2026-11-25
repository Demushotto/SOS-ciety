using System;
using System.Drawing;
using System.Windows.Forms;
using MySqlConnector;
using SeguimientoEducativo;

namespace SeguimientoEducativo.Presentacion
{
    /// <summary>
    /// Pantalla de inicio de sesion del docente que entra al sistema.
    /// Solicita ID docente, Nombre y Contrasena, validandose contra la
    /// base de datos (tabla usuario).
    /// </summary>
    public class FrmLoginDocente : Form
    {
        public int IdDocente { get; private set; }
        public string NombreDocente { get; private set; }

        TextBox _txtId, _txtNombre, _txtPassword;
        Button _btnIngresar;

        public FrmLoginDocente()
        {
            Text = "Iniciar sesión - Docente - Seguimiento Educativo";
            Size = new Size(560, 560);
            MinimumSize = new Size(480, 520);
            StartPosition = FormStartPosition.CenterScreen;
            Font = Styles.F("Segoe UI", 10F);
            BackColor = Styles.Fondo;
            MaximizeBox = false;
            AutoScaleMode = AutoScaleMode.Dpi;

            var header = CrearEncabezado();
            var contenido = CrearContenido();

            Controls.Add(contenido); // Fill
            Controls.Add(header);    // Top

            PrefilarDesdeBD();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _btnIngresar.Focus();
        }

        // ══════════════════════════════════════════════════════════════
        //  Interfaz
        // ══════════════════════════════════════════════════════════════
        Panel CrearEncabezado()
        {
            var p = new Panel
            {
                Dock = DockStyle.Top,
                Height = 104,
                BackColor = Styles.Navy
            };
            p.Controls.Add(Styles.EtiquetaFuerte("Acceso del docente",
                19F, Color.White, 28, 18));
            p.Controls.Add(Styles.Etiqueta(
                "Ingresa tus credenciales para administrar el seguimiento",
                "Segoe UI", 9.5F, Styles.TextoSuave, 30, 56));

            var icono = new Label
            {
                Text = "\uE77B",
                Font = Styles.F(Styles.Iconos, 26F),
                ForeColor = Styles.TextoSuave,
                Dock = DockStyle.Right,
                Width = 96,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            p.Controls.Add(icono);
            return p;
        }

        Panel CrearContenido()
        {
            var contenedor = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Styles.Fondo,
                Padding = new Padding(28, 24, 28, 24)
            };

            var borde = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Styles.Borde,
                Padding = new Padding(1)
            };
            var cuerpo = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(28, 22, 28, 22)
            };
            borde.Controls.Add(cuerpo);
            contenedor.Controls.Add(borde);

            var campos = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 7,
                BackColor = Color.White,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            campos.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            campos.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            campos.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            campos.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            campos.Controls.Add(CrearEtiqueta("ID docente"), 0, 0);

            _txtId = CrearCampo();
            _txtId.PlaceholderText = "Ej. 1";
            campos.Controls.Add(_txtId, 0, 1);

            campos.Controls.Add(CrearEtiqueta("Nombre completo"), 0, 2);

            _txtNombre = CrearCampo();
            _txtNombre.PlaceholderText = "Nombre y apellido del educador";
            campos.Controls.Add(_txtNombre, 0, 3);

            campos.Controls.Add(CrearEtiqueta("Contraseña"), 0, 4);

            _txtPassword = CrearCampo();
            _txtPassword.UseSystemPasswordChar = true;
            campos.Controls.Add(_txtPassword, 0, 5);

            var pie = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 102,
                BackColor = Color.White
            };

            _btnIngresar = Styles.Boton("Ingresar", Styles.Azul, Color.White);
            _btnIngresar.Dock = DockStyle.Top;
            _btnIngresar.Height = 46;
            _btnIngresar.Click += (s, e) => Ingresar();
            pie.Controls.Add(_btnIngresar);

            var nota = new Label
            {
                Text = "Acceso exclusivo para educadores de la " +
                       "Fundación Estrellas en la Calle.",
                Dock = DockStyle.Bottom,
                Height = 46,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Styles.GrisSuave,
                Font = Styles.F("Segoe UI", 9F),
                BackColor = Color.Transparent
            };
            pie.Controls.Add(nota);

            cuerpo.Controls.Add(campos); // Fill
            cuerpo.Controls.Add(pie);    // Bottom

            AcceptButton = _btnIngresar;
            return contenedor;
        }

        Label CrearEtiqueta(string texto)
        {
            return new Label
            {
                Text = texto,
                AutoSize = true,
                Font = Styles.F("Segoe UI Semibold", 9.5F),
                ForeColor = Styles.Gris,
                Margin = new Padding(0, 10, 0, 4),
                BackColor = Color.Transparent
            };
        }

        TextBox CrearCampo()
        {
            return new TextBox
            {
                Dock = DockStyle.Fill,
                Font = Styles.F("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 0, 8)
            };
        }

        // ══════════════════════════════════════════════════════════════
        //  Datos y validación
        // ══════════════════════════════════════════════════════════════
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
            catch { /* si falla la BD, dejar los campos vacios */ }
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
            if (string.IsNullOrWhiteSpace(_txtNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre del docente.",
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
                            "WHERE id_usuario = @id AND contrasena = @password " +
                            "AND CONCAT(nombre, ' ', apellido) = @nombre";
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@password", password);
                        cmd.Parameters.AddWithValue("@nombre",
                            _txtNombre.Text.Trim());
                        using var dr = cmd.ExecuteReader();
                        if (!dr.Read())
                        {
                            MessageBox.Show(
                                "ID, nombre o contraseña inválidos.",
                                Text, MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                            return;
                        }
                        IdDocente = id;
                        NombreDocente =
                            (dr["nombre"] + " " + dr["apellido"]).ToString();
                        Sesion.IdDocente = IdDocente;
                        Sesion.NombreDocente = NombreDocente;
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
    }
}
