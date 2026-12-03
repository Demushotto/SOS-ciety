using System;
using System.Drawing;
using System.Windows.Forms;
using MySqlConnector;
using SeguimientoEducativo;

namespace SeguimientoEducativo.Presentacion
{
    /// <summary>
    /// Formulario para registrar un estudiante nuevo en la base de datos.
    /// </summary>
    public class FrmAgregarEstudiante : Form
    {
        TextBox _txtCodigo, _txtNombre, _txtApellido, _txtContacto, _txtDireccion;

        public FrmAgregarEstudiante()
        {
            Text = "Añadir nuevo estudiante";
            Size = new Size(580, 520);
            MinimumSize = new Size(520, 480);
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
            var p = new Panel
            {
                Dock = DockStyle.Top,
                Height = 88,
                BackColor = Styles.Navy
            };
            p.Controls.Add(Styles.EtiquetaFuerte("Nuevo estudiante",
                18F, Color.White, 28, 16));
            p.Controls.Add(Styles.Etiqueta(
                "Completa los datos para registrarlo en la base",
                "Segoe UI", 9.5F, Styles.TextoSuave, 30, 50));
            return p;
        }

        Panel CrearContenido()
        {
            var contenedor = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Styles.Fondo,
                Padding = new Padding(28, 20, 28, 20)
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
                Padding = new Padding(24, 18, 24, 18)
            };
            borde.Controls.Add(cuerpo);
            contenedor.Controls.Add(borde);

            var campos = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 10,
                BackColor = Color.White,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int i = 0; i < 5; i++)
            {
                campos.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            }

            campos.Controls.Add(CrearEtiqueta("Código del estudiante *"), 0, 0);
            _txtCodigo = CrearCampo("Ej. SOS-00023");
            campos.Controls.Add(_txtCodigo, 0, 1);

            campos.Controls.Add(CrearEtiqueta("Nombre(s) *"), 0, 2);
            _txtNombre = CrearCampo("Nombres del estudiante");
            campos.Controls.Add(_txtNombre, 0, 3);

            campos.Controls.Add(CrearEtiqueta("Apellido(s) *"), 0, 4);
            _txtApellido = CrearCampo("Apellidos del estudiante");
            campos.Controls.Add(_txtApellido, 0, 5);

            campos.Controls.Add(CrearEtiqueta("Teléfono de contacto"), 0, 6);
            _txtContacto = CrearCampo("Opcional");
            campos.Controls.Add(_txtContacto, 0, 7);

            campos.Controls.Add(CrearEtiqueta("Dirección"), 0, 8);
            _txtDireccion = CrearCampo("Opcional");
            campos.Controls.Add(_txtDireccion, 0, 9);

            var pie = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 56,
                BackColor = Color.White
            };

            var acciones = new FlowLayoutPanel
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

            var btnGuardar = Styles.Boton("Guardar estudiante",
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
                BackColor = Color.Transparent
            };
        }

        TextBox CrearCampo(string placeholder)
        {
            return new TextBox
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
            string codigo = (_txtCodigo.Text ?? "").Trim();
            string nombre = (_txtNombre.Text ?? "").Trim();
            string apellido = (_txtApellido.Text ?? "").Trim();
            string contacto = (_txtContacto.Text ?? "").Trim();
            string direccion = (_txtDireccion.Text ?? "").Trim();

            if (codigo.Length == 0)
            {
                MessageBox.Show("Ingresa el código del estudiante.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtCodigo.Focus();
                return;
            }
            if (nombre.Length == 0)
            {
                MessageBox.Show("Ingresa el nombre del estudiante.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtNombre.Focus();
                return;
            }
            if (apellido.Length == 0)
            {
                MessageBox.Show("Ingresa el apellido del estudiante.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtApellido.Focus();
                return;
            }

            try
            {
                using var conn = Conexion.Abrir();
                conn.Open();
                using var cmd = new MySqlCommand(
                    "INSERT INTO estudiante " +
                    "(codigo_estudiante, nombre, apellido, " +
                    " numero_contacto, direccion) " +
                    "VALUES (@codigo, @nombre, @apellido, " +
                    "        @contacto, @direccion)", conn);
                cmd.Parameters.AddWithValue("@codigo", codigo);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@apellido", apellido);
                cmd.Parameters.AddWithValue("@contacto",
                    contacto.Length == 0 ? (object)DBNull.Value : contacto);
                cmd.Parameters.AddWithValue("@direccion",
                    direccion.Length == 0 ? (object)DBNull.Value : direccion);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Estudiante registrado correctamente.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show(
                    "Ya existe un estudiante con ese código.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo guardar el estudiante:\n" + Conexion.MensajeError(ex),
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
