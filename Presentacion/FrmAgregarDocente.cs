using System;
using System.Drawing;
using System.Windows.Forms;
using MySqlConnector;
using SeguimientoEducativo;

namespace SeguimientoEducativo.Presentacion
{
    /// <summary>
    /// Formulario para registrar un docente nuevo (tabla usuario,
    /// rol 'docente').
    /// </summary>
    public class FrmAgregarDocente : BentoForm
    {
        TextBox _txtNombre, _txtApellido, _txtCorreo, _txtPassword;
        Label _lblPasswordPolicy;

        public FrmAgregarDocente()
        {
            Text = "Añadir nuevo docente";
            Size = new Size(580, 560);
            MinimumSize = new Size(520, 520);
            StartPosition = FormStartPosition.CenterParent;
            Font = Styles.F("Segoe UI", 10F);
            BackColor = Styles.Fondo;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            AutoScaleMode = AutoScaleMode.Dpi;

            var header = CrearEncabezado();
            var contenido = CrearContenido();

            Controls.Add(contenido); // Fill
            Controls.Add(header);    // Top
        }

        Panel CrearEncabezado()
        {
            var p = new BufferedPanel
            {
                Dock = DockStyle.Top,
                Height = 88,
                BackColor = Styles.Navy
            };
            p.Controls.Add(Styles.EtiquetaFuerte("Nuevo docente",
                18F, Color.White, 28, 16));
            p.Controls.Add(Styles.Etiqueta(
                "El docente podrá iniciar sesión con su ID o correo",
                "Segoe UI", 9.5F, Styles.TextoSuave, 30, 50));
            return p;
        }

        Panel CrearContenido()
        {
            var contenedor = new BufferedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Styles.Fondo,
                Padding = new Padding(28, 20, 28, 20)
            };

            var borde = new BentoCard
            {
                Dock = DockStyle.Fill,
                FillColor = Color.White,
                BorderColor = Styles.Borde,
                BorderThickness = 1F,
                BorderRadius = 14F,
                Padding = new Padding(24, 18, 24, 18)
            };
            var cuerpo = borde;
            contenedor.Controls.Add(borde);

            var campos = new BufferedTableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 9,
                BackColor = Color.White,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int i = 0; i < 4; i++)
            {
                campos.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            }

            campos.Controls.Add(CrearEtiqueta("Nombre(s) *"), 0, 0);
            _txtNombre = CrearCampo("Nombres del docente");
            campos.Controls.Add(_txtNombre, 0, 1);

            campos.Controls.Add(CrearEtiqueta("Apellido(s) *"), 0, 2);
            _txtApellido = CrearCampo("Apellidos del docente");
            campos.Controls.Add(_txtApellido, 0, 3);

            campos.Controls.Add(CrearEtiqueta("Correo electrónico *"), 0, 4);
            _txtCorreo = CrearCampo("docente@estrellasenlacalle.org");
            campos.Controls.Add(_txtCorreo, 0, 5);

            campos.Controls.Add(CrearEtiqueta("Contraseña *"), 0, 6);
            _txtPassword = CrearCampo("Contraseña de acceso");
            _txtPassword.UseSystemPasswordChar = true;
            campos.Controls.Add(_txtPassword, 0, 7);
            campos.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            _lblPasswordPolicy = new Label
            {
                Text = PasswordPolicy.Description,
                AutoSize = true,
                MaximumSize = new Size(430, 0),
                Font = Styles.F("Segoe UI", 9F),
                ForeColor = Styles.GrisSuave,
                Margin = new Padding(0, 4, 0, 3)
            };
            campos.Controls.Add(_lblPasswordPolicy, 0, 8);
            _txtPassword.TextChanged += (s, e) =>
            {
                if (string.IsNullOrEmpty(_txtPassword.Text))
                {
                    _lblPasswordPolicy.Text = PasswordPolicy.Description;
                    _lblPasswordPolicy.ForeColor = Styles.GrisSuave;
                }
                else if (PasswordPolicy.IsValid(_txtPassword.Text))
                {
                    _lblPasswordPolicy.Text = "Contraseña segura.";
                    _lblPasswordPolicy.ForeColor = Styles.Verde;
                }
                else
                {
                    _lblPasswordPolicy.Text = PasswordPolicy.Description;
                    _lblPasswordPolicy.ForeColor = Styles.Rojo;
                }
            };

            var pie = new BufferedPanel
            {
                Dock = DockStyle.Bottom,
                Height = 56,
                BackColor = Color.White
            };

            var acciones = new BufferedFlowLayoutPanel
            {
                Dock = DockStyle.Right,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoSize = true,
                BackColor = Color.White
            };

            var btnCancelar = Styles.BotonContorno("Cancelar",
                Styles.Borde, Styles.Navy);
            btnCancelar.Width = 120;
            btnCancelar.DialogResult = DialogResult.Cancel;
            acciones.Controls.Add(btnCancelar);

            var btnGuardar = Styles.Boton("Guardar docente",
                Styles.Azul, Color.White);
            btnGuardar.Width = 180;
            btnGuardar.Margin = new Padding(8, 0, 0, 0);
            btnGuardar.Click += (s, e) => Guardar();
            acciones.Controls.Add(btnGuardar);

            pie.Controls.Add(acciones);

            cuerpo.Controls.Add(campos); // Fill
            cuerpo.Controls.Add(pie);    // Bottom

            AcceptButton = btnGuardar;
            CancelButton = btnCancelar;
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
                Margin = new Padding(0, 8, 0, 3),
                
            };
        }

        TextBox CrearCampo(string placeholder)
        {
            return new AnimatedTextBox
            {
                Dock = DockStyle.Fill,
                Font = Styles.F("Segoe UI", 10.5F),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = placeholder,
                Margin = new Padding(0, 0, 0, 6)
            };
        }

        void Guardar()
        {
            string nombre = (_txtNombre.Text ?? "").Trim();
            string apellido = (_txtApellido.Text ?? "").Trim();
            string correo = (_txtCorreo.Text ?? "").Trim();
            string password = _txtPassword.Text ?? "";

            if (nombre.Length == 0 || apellido.Length == 0)
            {
                MessageBox.Show("Ingresa el nombre y el apellido.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (correo.Length == 0 || !correo.Contains("@"))
            {
                MessageBox.Show("Ingresa un correo electrónico válido.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtCorreo.Focus();
                return;
            }
            password = password.Trim();
            if (!PasswordPolicy.IsValid(password))
            {
                MessageBox.Show(
                    "La contraseña no cumple los requisitos de seguridad:\n" +
                    PasswordPolicy.Description,
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtPassword.Focus();
                return;
            }

            try
            {
                using var conn = Conexion.Abrir();
                conn.Open();
                string uuidUsuario = Guid.NewGuid().ToString("D");
                using var cmd = new MySqlCommand(
                    "INSERT INTO usuario " +
                    "(uuid_usuario, nombre, apellido, correo, contrasena, rol) " +
                    "VALUES (@uuid, @nombre, @apellido, @correo, @password, 'docente')",
                    conn);
                cmd.Parameters.AddWithValue("@uuid", uuidUsuario);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@apellido", apellido);
                cmd.Parameters.AddWithValue("@correo", correo);
                cmd.Parameters.AddWithValue("@password", PasswordHasher.Hash(password));
                cmd.ExecuteNonQuery();

                MessageBox.Show("Docente registrado correctamente.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show(
                    "Ya existe un usuario con ese correo.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (MySqlException ex) when (ex.Number == 1054 &&
                ex.Message.IndexOf("uuid_usuario", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                MessageBox.Show(
                    "Falta actualizar la base de datos para UUID. Ejecuta una sola vez " +
                    "Documentacion\\11_MIGRACION_UUID_USUARIO.sql en Laragon/HeidiSQL.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo guardar el docente:\n" + Conexion.MensajeError(ex),
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
