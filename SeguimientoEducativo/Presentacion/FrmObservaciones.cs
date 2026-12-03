using System;
using System.Drawing;
using System.Windows.Forms;
using MySqlConnector;

namespace SeguimientoEducativo.Presentacion
{
    /// <summary>Historial y registro de observaciones del estudiante.</summary>
    public class FrmObservaciones : Form
    {
        readonly string _nombre;
        readonly string _codigo;
        int _idEstudiante;
        DataGridView _grid;
        Label _subtitulo, _total, _ultima, _vacio;

        public FrmObservaciones(string nombreEstudiante, string codigoEstudiante)
        {
            _nombre = nombreEstudiante ?? "";
            _codigo = codigoEstudiante ?? "";
            Text = "Observaciones - " + _nombre;
            Size = new Size(1080, 760);
            MinimumSize = new Size(860, 620);
            StartPosition = FormStartPosition.CenterScreen;
            Font = Styles.F("Segoe UI", 10F);
            BackColor = Styles.Fondo;
            AutoScaleMode = AutoScaleMode.Dpi;

            Controls.Add(CrearContenido());
            Controls.Add(CrearPie());
            Controls.Add(CrearEncabezado());
            CargarObservaciones();
        }

        Panel CrearEncabezado()
        {
            var p = new Panel { Dock = DockStyle.Top, Height = 96, BackColor = Styles.Navy };
            p.Controls.Add(Styles.EtiquetaFuerte("Observaciones", 20F, Color.White, 28, 18));
            _subtitulo = new Label { Text = _nombre + "  ·  Código " + _codigo,
                Font = Styles.F("Segoe UI", 9.5F), ForeColor = Styles.TextoSuave,
                AutoSize = true, BackColor = Color.Transparent, Location = new Point(30, 56) };
            p.Controls.Add(_subtitulo);
            var cerrar = new Button { Text = "\uE8BB", Font = Styles.F(Styles.Iconos, 12F),
                FlatStyle = FlatStyle.Flat, BackColor = Styles.Navy, ForeColor = Color.White,
                Dock = DockStyle.Right, Width = 56, Cursor = Cursors.Hand, UseVisualStyleBackColor = false };
            cerrar.FlatAppearance.BorderSize = 0;
            cerrar.Click += (s, e) => Close();
            p.Controls.Add(cerrar);
            return p;
        }

        Panel CrearPie()
        {
            var p = new Panel { Dock = DockStyle.Bottom, Height = 64, BackColor = Color.White,
                Padding = new Padding(24, 12, 24, 12) };
            p.Controls.Add(new Label { Text = "Las observaciones quedan asociadas al educador que las registra.",
                Dock = DockStyle.Fill, AutoSize = false, TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Styles.Gris, Font = Styles.F("Segoe UI", 9F), BackColor = Color.Transparent });
            var cerrar = Styles.BotonContorno("Cerrar", Styles.Borde, Styles.Navy);
            cerrar.Dock = DockStyle.Right; cerrar.Width = 130; cerrar.Click += (s, e) => Close();
            var nueva = Styles.Boton("Nueva observación", Styles.Azul, Color.White);
            nueva.Dock = DockStyle.Right; nueva.Width = 190; nueva.Margin = new Padding(10, 0, 0, 0);
            nueva.Click += NuevaObservacion;
            p.Controls.Add(cerrar); p.Controls.Add(nueva);
            return p;
        }

        Panel CrearContenido()
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Styles.Fondo, Padding = new Padding(28, 20, 28, 20) };
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
                BackColor = Styles.Fondo, Margin = new Padding(0) };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 104));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var resumen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1,
                BackColor = Styles.Fondo, Margin = new Padding(0, 0, 0, 16) };
            resumen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            resumen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            _total = new Label { Text = "0", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter,
                Font = Styles.F("Segoe UI Semibold", 22F), ForeColor = Styles.Navy, BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle, Padding = new Padding(8) };
            _ultima = new Label { Text = "—", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter,
                Font = Styles.F("Segoe UI Semibold", 18F), ForeColor = Styles.Navy, BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle, Padding = new Padding(8) };
            resumen.Controls.Add(TarjetaResumen("Total de observaciones", _total), 0, 0);
            resumen.Controls.Add(TarjetaResumen("Última observación", _ultima), 1, 0);

            var historial = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(18) };
            historial.Controls.Add(new Label { Text = "Historial de observaciones", Dock = DockStyle.Top, Height = 46,
                Font = Styles.F("Segoe UI Semibold", 14F), ForeColor = Styles.Navy, TextAlign = ContentAlignment.MiddleLeft });
            _grid = CrearGrid(); _grid.Dock = DockStyle.Fill;
            _vacio = new Label { Text = "Este estudiante aún no tiene observaciones registradas.", Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter, ForeColor = Styles.Gris, Font = Styles.F("Segoe UI", 11F), Visible = false };
            historial.Controls.Add(_grid); historial.Controls.Add(_vacio);
            layout.Controls.Add(resumen, 0, 0); layout.Controls.Add(historial, 0, 1);
            p.Controls.Add(layout);
            return p;
        }

        static Control TarjetaResumen(string titulo, Label valor)
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0, 0, 12, 0), Padding = new Padding(10) };
            p.Controls.Add(valor);
            p.Controls.Add(new Label { Text = titulo, Dock = DockStyle.Top, Height = 26, TextAlign = ContentAlignment.MiddleCenter,
                Font = Styles.F("Segoe UI", 9F), ForeColor = Styles.Gris, BackColor = Color.Transparent });
            return p;
        }

        static DataGridView CrearGrid()
        {
            var g = new DataGridView { ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false, RowHeadersVisible = false, MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells, BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None, ColumnHeadersHeight = 38,
                EnableHeadersVisualStyles = false, GridColor = Styles.Borde };
            g.ColumnHeadersDefaultCellStyle.BackColor = Styles.Navy;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = Styles.F("Segoe UI Semibold", 9F);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            g.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            g.DefaultCellStyle.Padding = new Padding(6);
            g.RowTemplate.MinimumHeight = 38;
            g.Columns.Add("Fecha", "Fecha"); g.Columns.Add("Materia", "Materia");
            g.Columns.Add("Educador", "Educador"); g.Columns.Add("Comentario", "Comentario");
            g.Columns[0].FillWeight = 14; g.Columns[1].FillWeight = 20;
            g.Columns[2].FillWeight = 22; g.Columns[3].FillWeight = 44;
            foreach (DataGridViewColumn col in g.Columns) { col.HeaderCell.Style.BackColor = Styles.Navy; col.HeaderCell.Style.ForeColor = Color.White; }
            return g;
        }

        void CargarObservaciones()
        {
            try
            {
                using var conn = Conexion.Abrir(); conn.Open();
                using (var buscar = new MySqlCommand("SELECT id_estudiante, CONCAT(nombre, ' ', apellido) AS nombre FROM estudiante WHERE codigo_estudiante = @codigo LIMIT 1", conn))
                {
                    buscar.Parameters.AddWithValue("@codigo", _codigo);
                    using var dr = buscar.ExecuteReader();
                    if (!dr.Read()) { _subtitulo.Text = "No se encontró el estudiante en la base de datos."; _grid.Visible = false; _vacio.Text = "No se encontró el estudiante."; _vacio.Visible = true; return; }
                    _idEstudiante = Convert.ToInt32(dr["id_estudiante"]);
                    _subtitulo.Text = dr["nombre"].ToString() + "  ·  Código " + _codigo;
                }
                _grid.Rows.Clear();
                using var cmd = new MySqlCommand("SELECT o.fecha, o.comentario, COALESCE(c.nombre, 'Sin materia') AS materia, CONCAT(u.nombre, ' ', u.apellido) AS educador FROM observacion o INNER JOIN usuario u ON u.id_usuario = o.id_usuario LEFT JOIN curso c ON c.id_curso = o.id_curso WHERE o.id_estudiante = @id ORDER BY o.fecha DESC, o.id_observacion DESC", conn);
                cmd.Parameters.AddWithValue("@id", _idEstudiante);
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read()) _grid.Rows.Add(Convert.ToDateTime(dr["fecha"]).ToString("dd/MM/yyyy"), dr["materia"].ToString(), dr["educador"].ToString(), dr["comentario"].ToString());
                }
                _total.Text = _grid.Rows.Count.ToString();
                _ultima.Text = _grid.Rows.Count > 0 ? _grid.Rows[0].Cells[0].Value.ToString() : "—";
                _grid.Visible = _grid.Rows.Count > 0;
                _vacio.Visible = _grid.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar las observaciones:\n" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void NuevaObservacion(object sender, EventArgs e)
        {
            if (_idEstudiante <= 0) { MessageBox.Show("No se encontró el estudiante.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            using var dlg = new FrmNuevaObservacion(_idEstudiante, _nombre, _codigo);
            if (dlg.ShowDialog(this) == DialogResult.OK) CargarObservaciones();
        }
    }

    internal sealed class FrmNuevaObservacion : Form
    {
        readonly int _idEstudiante;
        readonly TextBox _comentario;
        readonly DateTimePicker _fecha;
        readonly ComboBox _materia;

        public FrmNuevaObservacion(int idEstudiante, string nombre, string codigo)
        {
            _idEstudiante = idEstudiante;
            Text = "Nueva observación"; Size = new Size(560, 480); MinimumSize = new Size(480, 420);
            StartPosition = FormStartPosition.CenterParent; Font = Styles.F("Segoe UI", 10F);
            BackColor = Color.White; AutoScaleMode = AutoScaleMode.Dpi; FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            var header = new Panel { Dock = DockStyle.Top, Height = 90, BackColor = Styles.Navy };
            header.Controls.Add(Styles.EtiquetaFuerte("Nueva observación", 18F, Color.White, 24, 15));
            header.Controls.Add(new Label { Text = (nombre ?? "") + "  ·  " + (codigo ?? ""), AutoSize = true, Location = new Point(26, 54), ForeColor = Styles.TextoSuave, BackColor = Color.Transparent });
            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24) };
            body.Controls.Add(new Label { Text = "Fecha", Location = new Point(24, 18), AutoSize = true, ForeColor = Styles.Gris });
            _fecha = new DateTimePicker { Location = new Point(24, 44), Width = 200, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", MaxDate = DateTime.Today };
            body.Controls.Add(_fecha);
            body.Controls.Add(new Label { Text = "Materia", Location = new Point(24, 91), AutoSize = true, ForeColor = Styles.Gris });
            _materia = new ComboBox { Location = new Point(24, 117), Width = 470,
                DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            _materia.Items.Add(new MateriaOpcion(0, "Selecciona una materia"));
            _materia.SelectedIndex = 0;
            CargarMaterias();
            body.Controls.Add(_materia);
            body.Controls.Add(new Label { Text = "Observación", Location = new Point(24, 160), AutoSize = true, ForeColor = Styles.Gris });
            _comentario = new TextBox { Location = new Point(24, 186), Size = new Size(470, 145), Multiline = true, ScrollBars = ScrollBars.Vertical, MaxLength = 2000, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            body.Controls.Add(_comentario);
            var botones = new Panel { Dock = DockStyle.Bottom, Height = 62, Padding = new Padding(20, 10, 20, 10), BackColor = Color.White };
            var cancelar = Styles.BotonContorno("Cancelar", Styles.Borde, Styles.Navy); cancelar.Dock = DockStyle.Right; cancelar.Width = 120; cancelar.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            var guardar = Styles.Boton("Guardar", Styles.Azul, Color.White); guardar.Dock = DockStyle.Right; guardar.Width = 130; guardar.Click += Guardar;
            botones.Controls.Add(cancelar); botones.Controls.Add(guardar);
            Controls.Add(body); Controls.Add(botones); Controls.Add(header);
            AcceptButton = guardar; CancelButton = cancelar;
        }

        void CargarMaterias()
        {
            try
            {
                using var conn = Conexion.Abrir(); conn.Open();
                using var cmd = new MySqlCommand("SELECT c.id_curso, c.nombre FROM inscripciones i INNER JOIN curso c ON c.id_curso = i.id_curso WHERE i.id_estudiante = @id ORDER BY c.nombre", conn);
                cmd.Parameters.AddWithValue("@id", _idEstudiante);
                using var dr = cmd.ExecuteReader();
                while (dr.Read()) _materia.Items.Add(new MateriaOpcion(Convert.ToInt32(dr["id_curso"]), dr["nombre"].ToString()));
                _materia.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar las materias del estudiante:\n" + ex.Message,
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void Guardar(object sender, EventArgs e)
        {
            string texto = (_comentario.Text ?? "").Trim();
            if (!Sesion.HayDocente) { MessageBox.Show("No hay un educador en sesión. Vuelve a iniciar sesión.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var seleccion = _materia.SelectedItem as MateriaOpcion;
            if (seleccion == null || seleccion.Id <= 0) { MessageBox.Show("Selecciona la materia relacionada con esta observación.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); _materia.Focus(); return; }
            if (texto.Length == 0) { MessageBox.Show("Escribe un comentario antes de guardar.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); _comentario.Focus(); return; }
            if (texto.Length < 5) { MessageBox.Show("El comentario debe tener al menos 5 caracteres.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); _comentario.Focus(); return; }
            if (_fecha.Value.Date > DateTime.Today) { MessageBox.Show("La fecha no puede ser futura.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using var conn = Conexion.Abrir(); conn.Open();
                using var cmd = new MySqlCommand("INSERT INTO observacion (fecha, comentario, id_estudiante, id_usuario, id_curso) VALUES (@fecha, @comentario, @estudiante, @usuario, @curso)", conn);
                cmd.Parameters.AddWithValue("@fecha", _fecha.Value.Date); cmd.Parameters.AddWithValue("@comentario", texto);
                cmd.Parameters.AddWithValue("@estudiante", _idEstudiante); cmd.Parameters.AddWithValue("@usuario", Sesion.IdDocente);
                cmd.Parameters.AddWithValue("@curso", seleccion.Id);
                cmd.ExecuteNonQuery(); DialogResult = DialogResult.OK; Close();
            }
            catch (Exception ex) { MessageBox.Show("No se pudo guardar la observación:\n" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        sealed class MateriaOpcion
        {
            public int Id { get; }
            readonly string _nombre;
            public MateriaOpcion(int id, string nombre) { Id = id; _nombre = nombre; }
            public override string ToString() => _nombre;
        }
    }
}
