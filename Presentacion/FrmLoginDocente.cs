using System;
using System.Drawing;
using System.Windows.Forms;
using MySqlConnector;
using SeguimientoEducativo;

namespace SeguimientoEducativo.Presentacion
{
    /// <summary>
    /// Inicio de sesión para Docente o Administrador.
    /// Acepta el ID numérico o el correo electrónico junto con la
    /// contraseña. Valida el rol seleccionado en la pantalla anterior.
    /// </summary>
    public class FrmLoginDocente : BentoForm
    {
        public int IdDocente { get; private set; }
        public string NombreDocente { get; private set; }
        public bool EsAdmin { get; private set; }

        TextBox _txtUsuario, _txtPassword;
        Button _btnIngresar;

        public FrmLoginDocente(bool esAdmin)
        {
            EsAdmin = esAdmin;

            Text = "Iniciar sesión - " +
                (esAdmin ? "Administrador" : "Docente") +
                " - Seguimiento Educativo";
            Size = new Size(560, 520);
            MinimumSize = new Size(480, 480);
            StartPosition = FormStartPosition.CenterScreen;
            Font = Styles.F("Segoe UI", 10F);
            BackColor = Styles.Fondo;
            MaximizeBox = false;
            AutoScaleMode = AutoScaleMode.Dpi;

            var header = CrearEncabezado();
            var contenido = CrearContenido();

            Controls.Add(contenido); // Fill
            Controls.Add(header);    // Top
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _txtUsuario.Focus();
        }

        // ══════════════════════════════════════════════════════════════
        //  Interfaz
        // ══════════════════════════════════════════════════════════════
        Panel CrearEncabezado()
        {
            var p = new BufferedPanel
            {
                Dock = DockStyle.Top,
                Height = 104,
                BackColor = Styles.Navy
            };
            p.Controls.Add(Styles.EtiquetaFuerte(
                EsAdmin ? "Acceso del administrador" : "Acceso del docente",
                19F, Color.White, 28, 18));
            p.Controls.Add(Styles.Etiqueta(
                "Ingresa tu ID numérico o correo (no tu nombre) y tu contraseña",
                "Segoe UI", 9.5F, Styles.TextoSuave, 30, 56));

            var icono = new Label
            {
                Text = EsAdmin ? "\uE7AD" : "\uE77B",
                Font = Styles.F(Styles.Iconos, 26F),
                ForeColor = Styles.TextoSuave,
                Dock = DockStyle.Right,
                Width = 96,
                TextAlign = ContentAlignment.MiddleCenter,
                
            };
            p.Controls.Add(icono);
            return p;
        }

        Panel CrearContenido()
        {
            var contenedor = new BufferedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Styles.Fondo,
                Padding = new Padding(28, 24, 28, 24)
            };

            var borde = new BentoCard
            {
                Dock = DockStyle.Fill,
                FillColor = Color.White,
                BorderColor = Styles.Borde,
                BorderThickness = 1F,
                BorderRadius = 14F,
                Padding = new Padding(28, 22, 28, 22)
            };
            var cuerpo = borde;
            contenedor.Controls.Add(borde);

            var campos = new BufferedTableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                BackColor = Color.White,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            campos.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            campos.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            campos.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            campos.Controls.Add(CrearEtiqueta("ID o correo electrónico"), 0, 0);

            _txtUsuario = CrearCampo();
            _txtUsuario.PlaceholderText = "Ej. 1 o correo@estrellasenlacalle.org";
            campos.Controls.Add(_txtUsuario, 0, 1);

            campos.Controls.Add(CrearEtiqueta("Contraseña"), 0, 2);

            _txtPassword = CrearCampo();
            _txtPassword.UseSystemPasswordChar = true;
            campos.Controls.Add(_txtPassword, 0, 3);

            var pie = new BufferedPanel
            {
                Dock = DockStyle.Bottom,
                Height = 126,
                BackColor = Color.White
            };

            _btnIngresar = Styles.Boton("Ingresar", Styles.Azul, Color.White);
            _btnIngresar.Dock = DockStyle.Fill;
            _btnIngresar.Margin = new Padding(0, 0, 0, 4);
            _btnIngresar.Click += (s, e) => Ingresar();

            var btnVolver = Styles.BotonContorno(
                "Volver a elegir rol", Styles.Borde, Styles.Navy);
            btnVolver.Dock = DockStyle.Fill;
            btnVolver.Margin = new Padding(0, 0, 0, 0);
            btnVolver.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            var acciones = new BufferedTableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.White,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            acciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            acciones.RowStyles.Add(new RowStyle(SizeType.Percent, 56F));
            acciones.RowStyles.Add(new RowStyle(SizeType.Percent, 44F));
            acciones.Controls.Add(_btnIngresar, 0, 0);
            acciones.Controls.Add(btnVolver, 0, 1);

            var nota = new Label
            {
                Text = EsAdmin
                    ? "Acceso exclusivo para administradores del sistema."
                    : "Acceso exclusivo para educadores de la Fundación.",
                Dock = DockStyle.Bottom,
                Height = 46,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Styles.GrisSuave,
                Font = Styles.F("Segoe UI", 9F),
                
            };
            pie.Controls.Add(acciones);
            pie.Controls.Add(nota);

            cuerpo.Controls.Add(campos); // Fill
            cuerpo.Controls.Add(pie);    // Bottom

            AcceptButton = _btnIngresar;
            CancelButton = btnVolver;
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
                
            };
        }

        TextBox CrearCampo()
        {
            return new AnimatedTextBox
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
        void Ingresar()
        {
            string usuario = (_txtUsuario.Text ?? "").Trim();
            string password = _txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(usuario))
            {
                MessageBox.Show("Ingrese su ID o correo electrónico.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtUsuario.Focus();
                return;
            }
            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Ingrese su contraseña.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtPassword.Focus();
                return;
            }

            string rolEsperado = EsAdmin ? "admin" : "docente";

            try
            {
                using var conn = Conexion.Abrir();
                conn.Open();
                int idUsuario;
                string nombreCompleto;
                string uuidUsuario;
                string rol;
                string upgradedPassword;
                using (var cmd = new MySqlCommand(
                    "SELECT id_usuario, uuid_usuario, nombre, apellido, correo, rol, contrasena " +
                    "FROM usuario " +
                    "WHERE (id_usuario = @id OR correo = @correo) LIMIT 1", conn))
                {
                    cmd.Parameters.AddWithValue("@id",
                        int.TryParse(usuario, out int id) ? id : 0);
                    cmd.Parameters.AddWithValue("@correo", usuario);
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            MostrarCredencialesIncorrectas();
                            return;
                        }

                        string storedPassword = dr["contrasena"].ToString();
                        if (!PasswordHasher.Verify(password, storedPassword, out upgradedPassword))
                        {
                            MostrarCredencialesIncorrectas();
                            return;
                        }

                        idUsuario = Convert.ToInt32(dr["id_usuario"]);
                        uuidUsuario = dr["uuid_usuario"] == DBNull.Value ? null : dr["uuid_usuario"].ToString();
                        nombreCompleto = (dr["nombre"] + " " + dr["apellido"]).ToString();
                        rol = dr["rol"].ToString();
                    }
                }

                if (upgradedPassword != null)
                {
                    using var upgrade = new MySqlCommand(
                        "UPDATE usuario SET contrasena=@password WHERE id_usuario=@id", conn);
                    upgrade.Parameters.AddWithValue("@password", upgradedPassword);
                    upgrade.Parameters.AddWithValue("@id", idUsuario);
                    upgrade.ExecuteNonQuery();
                }

                if (!string.Equals(rol, rolEsperado,
                        StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        EsAdmin
                            ? "Esta cuenta no tiene permisos de administrador."
                            : "Esta cuenta es de administrador. " +
                              "Selecciona Administrador en la pantalla anterior.",
                        Text, MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                IdDocente = idUsuario;
                NombreDocente = nombreCompleto;
                Sesion.UuidUsuario = uuidUsuario;
                Sesion.IdDocente = IdDocente;
                Sesion.NombreDocente = NombreDocente;
                Sesion.EsAdmin = EsAdmin;
            }
            catch (MySqlException ex) when (ex.Number == 1054 &&
                ex.Message.IndexOf("uuid_usuario", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                MessageBox.Show(
                    "Falta actualizar la base de datos para UUID. En Laragon/HeidiSQL, " +
                    "ejecuta una sola vez Documentacion\\11_MIGRACION_UUID_USUARIO.sql " +
                    "y vuelve a iniciar sesión.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Conexion.MensajeError(ex),
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        void MostrarCredencialesIncorrectas()
        {
            MessageBox.Show(
                "ID/correo o contraseña incorrectos.\n\n" +
                "Usa tu ID numérico (por ejemplo, 1) o tu correo " +
                "completo; no escribas tu nombre.",
                Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
