using System;
using System.Drawing;
using System.Windows.Forms;
using MySqlConnector;
using SeguimientoEducativo;
using SeguimientoEducativo.Datos;

namespace SeguimientoEducativo.Presentacion
{
    /// <summary>
    /// Formulario para crear una materia (tabla curso). La materia
    /// aparece de inmediato en el panel de Materias y puede asignarse
    /// a un docente o inscribirse a un alumno.
    /// </summary>
    public class FrmAgregarMateria : BentoForm
    {
        TextBox _txtNombre, _txtDescripcion;
        DateTimePicker _dtpFecha;

        public FrmAgregarMateria()
        {
            Text = "Añadir nueva materia";
            Size = new Size(580, 480);
            MinimumSize = new Size(520, 440);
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
            p.Controls.Add(Styles.EtiquetaFuerte("Nueva materia",
                18F, Color.White, 28, 16));
            p.Controls.Add(Styles.Etiqueta(
                "Después podrás asignarle un docente y alumnos",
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
                RowCount = 6,
                BackColor = Color.White,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            campos.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            campos.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            campos.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));

            campos.Controls.Add(CrearEtiqueta("Nombre de la materia *"), 0, 0);
            _txtNombre = CrearCampo("Ej. Taller de lectura");
            campos.Controls.Add(_txtNombre, 0, 1);

            campos.Controls.Add(CrearEtiqueta("Descripción"), 0, 2);
            _txtDescripcion = CrearCampo("Opcional");
            campos.Controls.Add(_txtDescripcion, 0, 3);

            campos.Controls.Add(CrearEtiqueta("Fecha de inicio"), 0, 4);
            _dtpFecha = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Font = Styles.F("Segoe UI", 10.5F),
                Margin = new Padding(0, 0, 0, 6)
            };
            _dtpFecha.Value = DateTime.Today;
            campos.Controls.Add(_dtpFecha, 0, 5);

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

            var btnGuardar = Styles.Boton("Guardar materia",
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
            string descripcion = (_txtDescripcion.Text ?? "").Trim();

            if (nombre.Length == 0)
            {
                MessageBox.Show("Ingresa el nombre de la materia.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtNombre.Focus();
                return;
            }

            try
            {
                using var conn = Conexion.Abrir();
                conn.Open();
                using var cmd = new MySqlCommand(
                    "INSERT INTO curso (nombre, fecha, descripcion) " +
                    "VALUES (@nombre, @fecha, @descripcion)", conn);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@fecha", _dtpFecha.Value.Date);
                cmd.Parameters.AddWithValue("@descripcion",
                    descripcion.Length == 0
                        ? (object)DBNull.Value : descripcion);
                cmd.ExecuteNonQuery();

                bool avisosListos = ServicioNotificaciones.NotificarNuevaMateria(nombre);

                MessageBox.Show(avisosListos
                    ? "Materia creada correctamente. Se avisó a los usuarios del sistema."
                    : "Materia creada correctamente. Para compartir el aviso, " +
                      "instala primero Documentacion\\13_MIGRACION_NOTIFICACIONES.sql.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show(
                    "Ya existe una materia con ese nombre.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo guardar la materia:\n" + Conexion.MensajeError(ex),
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
