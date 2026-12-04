using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using SeguimientoEducativo.Datos;

namespace SeguimientoEducativo.Presentacion
{
                                                                                      
    public sealed class FrmCursos : Form
    {
        readonly string _nombreEstudiante;
        readonly string _codigoEstudiante;
        int _idEstudiante;
        bool _cargando;
        List<CursoResumen> _cursos = new List<CursoResumen>();
        ListBox _listaCursos;
        DataGridView _gridActividades;
        Label _lblSubtitulo, _lblCursos, _lblActividades, _lblEvaluaciones;
        Label _lblCurso, _lblFecha, _lblDescripcion, _lblVacioCursos, _lblVacioActividades;
        Button _btnActividad;

        public FrmCursos(string nombreEstudiante, string codigoEstudiante)
        {
            _nombreEstudiante = nombreEstudiante ?? "";
            _codigoEstudiante = codigoEstudiante ?? "";
            Text = "Cursos - " + _nombreEstudiante;
            Size = new Size(1120, 760);
            MinimumSize = new Size(900, 620);
            StartPosition = FormStartPosition.CenterScreen;
            Font = Styles.F("Segoe UI", 10F);
            BackColor = Styles.Fondo;
            AutoScaleMode = AutoScaleMode.Dpi;

            Controls.Add(CrearContenido());
            Controls.Add(CrearPie());
            Controls.Add(CrearEncabezado());
            Load += (s, e) => CargarCursos();
        }

        Panel CrearEncabezado()
        {
            var p = new Panel { Dock = DockStyle.Top, Height = 96, BackColor = Styles.Navy };
            p.Controls.Add(Styles.EtiquetaFuerte("Cursos", 20F, Color.White, 28, 17));
            _lblSubtitulo = new Label { Text = _nombreEstudiante + "  ·  Código " + _codigoEstudiante,
                Font = Styles.F("Segoe UI", 9.5F), ForeColor = Styles.TextoSuave,
                AutoSize = true, BackColor = Color.Transparent, Location = new Point(30, 56) };
            p.Controls.Add(_lblSubtitulo);
            var cerrar = new Button { Text = "\uE8BB", Font = Styles.F(Styles.Iconos, 12F),
                FlatStyle = FlatStyle.Flat, BackColor = Styles.Navy, ForeColor = Color.White,
                Dock = DockStyle.Right, Width = 56, Cursor = Cursors.Hand, UseVisualStyleBackColor = false };
            cerrar.FlatAppearance.BorderSize = 0; cerrar.Click += (s, e) => Close();
            p.Controls.Add(cerrar);
            return p;
        }

        Panel CrearPie()
        {
            var p = new Panel { Dock = DockStyle.Bottom, Height = 66, BackColor = Color.White,
                Padding = new Padding(22, 12, 22, 12) };
            p.Controls.Add(new Label { Text = "Inscripciones y actividades guardadas en sos_star.", Dock = DockStyle.Fill,
                AutoSize = false, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Styles.Gris,
                Font = Styles.F("Segoe UI", 9F), BackColor = Color.Transparent });
            var cerrar = Styles.BotonContorno("Cerrar", Styles.Borde, Styles.Navy);
            cerrar.Dock = DockStyle.Right; cerrar.Width = 120; cerrar.Click += (s, e) => Close();
            _btnActividad = Styles.BotonContorno("Agregar actividad", Styles.Borde, Styles.Azul);
            _btnActividad.Dock = DockStyle.Right; _btnActividad.Width = 170; _btnActividad.Enabled = false;
            _btnActividad.Click += AgregarActividad;
            var inscribir = Styles.Boton("Inscribir en curso", Styles.Azul, Color.White);
            inscribir.Dock = DockStyle.Right; inscribir.Width = 170; inscribir.Click += InscribirCurso;
            p.Controls.Add(cerrar); p.Controls.Add(_btnActividad); p.Controls.Add(inscribir);
            return p;
        }

        Panel CrearContenido()
        {
            var outer = new Panel { Dock = DockStyle.Fill, BackColor = Styles.Fondo,
                Padding = new Padding(26, 18, 26, 18) };
            var stack = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1,
                RowCount = 2, BackColor = Styles.Fondo, Margin = new Padding(0) };
            stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 102));
            stack.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var resumen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3,
                RowCount = 1, BackColor = Styles.Fondo, Margin = new Padding(0, 0, 0, 12) };
            for (int i = 0; i < 3; i++) resumen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
            _lblCursos = new Label(); _lblActividades = new Label(); _lblEvaluaciones = new Label();
            resumen.Controls.Add(TarjetaResumen("Cursos inscritos", _lblCursos), 0, 0);
            resumen.Controls.Add(TarjetaResumen("Actividades", _lblActividades), 1, 0);
            resumen.Controls.Add(TarjetaResumen("Evaluaciones", _lblEvaluaciones), 2, 0);

            var columnas = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2,
                RowCount = 1, BackColor = Styles.Fondo, Margin = new Padding(0) };
            columnas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            columnas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            columnas.Controls.Add(CrearPanelCursos(), 0, 0);
            columnas.Controls.Add(CrearPanelDetalle(), 1, 0);
            stack.Controls.Add(resumen, 0, 0); stack.Controls.Add(columnas, 0, 1);
            outer.Controls.Add(stack);
            return outer;
        }

        static Panel TarjetaResumen(string titulo, Label valor)
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.White,
                Margin = new Padding(0, 0, 10, 0), Padding = new Padding(8), BorderStyle = BorderStyle.FixedSingle };
            valor.Text = "—"; valor.Dock = DockStyle.Fill; valor.TextAlign = ContentAlignment.MiddleCenter;
            valor.Font = Styles.F("Segoe UI Semibold", 22F); valor.ForeColor = Styles.Navy;
            p.Controls.Add(valor);
            p.Controls.Add(new Label { Text = titulo, Dock = DockStyle.Top, Height = 25,
                TextAlign = ContentAlignment.MiddleCenter, Font = Styles.F("Segoe UI", 9F),
                ForeColor = Styles.Gris, BackColor = Color.Transparent });
            return p;
        }

        Panel CrearPanelCursos()
        {
            var panel = Tarjeta();
            panel.Margin = new Padding(0, 0, 8, 0);
            panel.Controls.Add(new Label { Text = "Mis cursos", Dock = DockStyle.Top, Height = 42,
                Font = Styles.F("Segoe UI Semibold", 13F), ForeColor = Styles.Navy,
                TextAlign = ContentAlignment.MiddleLeft });
            _listaCursos = new ListBox { Dock = DockStyle.Fill, BorderStyle = BorderStyle.None,
                IntegralHeight = false, Font = Styles.F("Segoe UI", 10F), BackColor = Color.White,
                DisplayMember = "Nombre" };
            _listaCursos.SelectedIndexChanged += (s, e) => CargarDetalle();
            _lblVacioCursos = new Label { Text = "Este estudiante todavía no está inscrito en ningún curso.",
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Styles.Gris, Font = Styles.F("Segoe UI", 10F), Visible = false };
            panel.Controls.Add(_listaCursos); panel.Controls.Add(_lblVacioCursos);
            return panel;
        }

        Panel CrearPanelDetalle()
        {
            var panel = Tarjeta();
            panel.Margin = new Padding(8, 0, 0, 0);
            var encabezado = new Panel { Dock = DockStyle.Top, Height = 112, BackColor = Color.White };
            _lblCurso = new Label { Text = "Selecciona un curso", Dock = DockStyle.Top, Height = 32,
                Font = Styles.F("Segoe UI Semibold", 13F), ForeColor = Styles.Navy };
            _lblFecha = new Label { Text = "", Dock = DockStyle.Top, Height = 25,
                Font = Styles.F("Segoe UI", 9F), ForeColor = Styles.Gris };
            _lblDescripcion = new Label { Text = "", Dock = DockStyle.Fill,
                Font = Styles.F("Segoe UI", 9.5F), ForeColor = Styles.Gris,
                AutoEllipsis = true, TextAlign = ContentAlignment.TopLeft };
            encabezado.Controls.Add(_lblDescripcion); encabezado.Controls.Add(_lblFecha); encabezado.Controls.Add(_lblCurso);
            panel.Controls.Add(_gridActividades = CrearGridActividades());
            _lblVacioActividades = new Label { Text = "Selecciona un curso para ver sus actividades.",
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Styles.Gris, Font = Styles.F("Segoe UI", 10F) };
            panel.Controls.Add(_lblVacioActividades);
            panel.Controls.Add(encabezado);
            return panel;
        }

        static DataGridView CrearGridActividades()
        {
            var g = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false, MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false, AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                ColumnHeadersHeight = 38,
                EnableHeadersVisualStyles = false, GridColor = Styles.Borde };
            g.ColumnHeadersDefaultCellStyle.BackColor = Styles.Navy;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = Styles.F("Segoe UI Semibold", 9F);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            g.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            g.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Semana", DataPropertyName = "Semana", FillWeight = 24 });
            g.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Fecha", DataPropertyName = "Fecha", FillWeight = 20 });
            g.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Actividad", DataPropertyName = "Nombre", FillWeight = 26 });
            g.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Descripción", DataPropertyName = "Descripcion", FillWeight = 40 });
            foreach (DataGridViewColumn c in g.Columns)
            { c.HeaderCell.Style.BackColor = Styles.Navy; c.HeaderCell.Style.ForeColor = Color.White; }
            return g;
        }

        static Panel Tarjeta()
        {
            return new Panel { Dock = DockStyle.Fill, BackColor = Color.White,
                Padding = new Padding(15), BorderStyle = BorderStyle.FixedSingle };
        }

        void CargarCursos(int idSeleccionado = 0)
        {
            try
            {
                _idEstudiante = RepositorioCursos.ObtenerIdEstudiante(_codigoEstudiante);
                if (_idEstudiante <= 0)
                {
                    _lblSubtitulo.Text = "No se encontró el estudiante en la base de datos.";
                    _listaCursos.DataSource = null;
                    _lblVacioCursos.Visible = true;
                    _lblVacioActividades.Text = "No se encontró el estudiante.";
                    _lblVacioActividades.Visible = true;
                    _btnActividad.Enabled = false;
                    return;
                }

                _cargando = true;
                _cursos = RepositorioCursos.ListarDelEstudiante(_idEstudiante);
                _listaCursos.DataSource = null;
                _listaCursos.DataSource = _cursos;
                _lblCursos.Text = _cursos.Count.ToString();
                int actividades = 0, evaluaciones = 0;
                foreach (var curso in _cursos) { actividades += curso.Actividades; evaluaciones += curso.Evaluaciones; }
                _lblActividades.Text = actividades.ToString();
                _lblEvaluaciones.Text = evaluaciones.ToString();
                _lblVacioCursos.Visible = _cursos.Count == 0;
                if (_cursos.Count == 0)
                {
                    _btnActividad.Enabled = false;
                    _lblCurso.Text = "Sin cursos inscritos"; _lblFecha.Text = ""; _lblDescripcion.Text = "";
                    _gridActividades.DataSource = null; _gridActividades.Visible = false;
                    _lblVacioActividades.Text = "Inscribe al estudiante en un curso para ver su detalle.";
                    _lblVacioActividades.Visible = true;
                }
                else
                {
                    _gridActividades.Visible = true;
                    _lblVacioActividades.Visible = false;
                    int indice = idSeleccionado > 0 ? _cursos.FindIndex(c => c.Id == idSeleccionado) : -1;
                    _listaCursos.SelectedIndex = indice >= 0 ? indice : 0;
                    _cargando = false;
                    CargarDetalle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar los cursos:\n" + ex.Message,
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { _cargando = false; }
        }

        void CargarDetalle()
        {
            if (_cargando) return;
            var curso = _listaCursos.SelectedItem as CursoResumen;
            if (curso == null) { _btnActividad.Enabled = false; return; }
            _btnActividad.Enabled = true;
            _lblCurso.Text = curso.Nombre;
            _lblFecha.Text = "Fecha: " + (curso.Fecha.HasValue ? curso.Fecha.Value.ToString("dd/MM/yyyy") : "Sin fecha");
            _lblDescripcion.Text = string.IsNullOrWhiteSpace(curso.Descripcion) ? "Sin descripción." : curso.Descripcion;
            try
            {
                var datos = RepositorioCursos.ListarActividades(curso.Id);
                var filas = new List<FilaActividad>();
                foreach (var a in datos)
                {
                    int semana = ISOWeek.GetWeekOfYear(a.Fecha);
                    int anio = ISOWeek.GetYear(a.Fecha);
                    filas.Add(new FilaActividad { Semana = "Semana " + semana + " / " + anio,
                        Fecha = a.Fecha.ToString("dd/MM/yyyy"), Nombre = a.Nombre,
                        Descripcion = string.IsNullOrWhiteSpace(a.Descripcion) ? "—" : a.Descripcion });
                }
                _gridActividades.DataSource = null;
                _gridActividades.DataSource = filas;
                _gridActividades.Visible = datos.Count > 0;
                _lblVacioActividades.Text = "Este curso todavía no tiene actividades registradas.";
                _lblVacioActividades.Visible = datos.Count == 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar las actividades:\n" + ex.Message,
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void InscribirCurso(object sender, EventArgs e)
        {
            if (_idEstudiante <= 0) { MessageBox.Show("No se encontró el estudiante.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            using var dlg = new FrmInscribirCurso(_idEstudiante, _nombreEstudiante);
            if (dlg.ShowDialog(this) == DialogResult.OK) CargarCursos(dlg.IdCursoInscrito);
        }

        void AgregarActividad(object sender, EventArgs e)
        {
            var curso = _listaCursos.SelectedItem as CursoResumen;
            if (curso == null) return;
            using var dlg = new FrmNuevaActividad(curso.Nombre);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            var resultado = RepositorioCursos.RegistrarActividad(curso.Id,
                dlg.NombreActividad, dlg.DescripcionActividad, dlg.FechaActividad);
            if (!resultado.Ok)
            {
                MessageBox.Show(resultado.Mensaje, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show("La actividad se registró correctamente.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            CargarCursos(curso.Id);
        }

        sealed class FilaActividad
        {
            public string Semana { get; set; }
            public string Fecha { get; set; }
            public string Nombre { get; set; }
            public string Descripcion { get; set; }
        }
    }

    internal sealed class FrmInscribirCurso : Form
    {
        readonly int _idEstudiante;
        readonly ComboBox _cboCursos;
        readonly Label _lblDetalle;
        readonly Button _btnInscribir;
        public int IdCursoInscrito { get; private set; }

        public FrmInscribirCurso(int idEstudiante, string nombreEstudiante)
        {
            _idEstudiante = idEstudiante;
            Text = "Inscribir en curso"; Size = new Size(600, 500); MinimumSize = new Size(520, 440);
            StartPosition = FormStartPosition.CenterParent; FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false; Font = Styles.F("Segoe UI", 10F); BackColor = Color.White;
            var header = new Panel { Dock = DockStyle.Top, Height = 86, BackColor = Styles.Navy };
            header.Controls.Add(Styles.EtiquetaFuerte("Inscribir en curso", 18F, Color.White, 24, 12));
            header.Controls.Add(new Label { Text = nombreEstudiante ?? "", Location = new Point(26, 51), AutoSize = true,
                ForeColor = Styles.TextoSuave, BackColor = Color.Transparent });
            var contenido = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24) };
            contenido.Controls.Add(new Label { Text = "Curso disponible", Location = new Point(24, 22), AutoSize = true, ForeColor = Styles.Gris });
            _cboCursos = new ComboBox { Location = new Point(24, 50), Width = 500, DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, DisplayMember = "Nombre" };
            _cboCursos.SelectedIndexChanged += (s, e) => MostrarDetalle();
            contenido.Controls.Add(_cboCursos);
            _lblDetalle = new Label { Location = new Point(24, 98), Size = new Size(500, 190), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                ForeColor = Styles.Gris, AutoEllipsis = true };
            contenido.Controls.Add(_lblDetalle);
            var acciones = new Panel { Dock = DockStyle.Bottom, Height = 64, Padding = new Padding(20, 10, 20, 10) };
            var cancelar = Styles.BotonContorno("Cancelar", Styles.Borde, Styles.Navy); cancelar.Dock = DockStyle.Right; cancelar.Width = 120; cancelar.DialogResult = DialogResult.Cancel;
            _btnInscribir = Styles.Boton("Inscribir", Styles.Azul, Color.White); _btnInscribir.Dock = DockStyle.Right; _btnInscribir.Width = 130; _btnInscribir.Click += Confirmar;
            acciones.Controls.Add(cancelar); acciones.Controls.Add(_btnInscribir);
            Controls.Add(contenido); Controls.Add(acciones); Controls.Add(header);
            CancelButton = cancelar; AcceptButton = _btnInscribir;
            CargarDisponibles();
        }

        void CargarDisponibles()
        {
            try
            {
                var disponibles = RepositorioCursos.ListarDisponibles(_idEstudiante);
                _cboCursos.DataSource = disponibles;
                if (disponibles.Count == 0)
                {
                    _lblDetalle.Text = "El estudiante ya está inscrito en todos los cursos.";
                    _btnInscribir.Enabled = false;
                }
                else MostrarDetalle();
            }
            catch (Exception ex)
            {
                _lblDetalle.Text = "No se pudieron consultar los cursos disponibles.";
                _btnInscribir.Enabled = false;
                MessageBox.Show(_lblDetalle.Text + "\n" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void MostrarDetalle()
        {
            var curso = _cboCursos.SelectedItem as CursoResumen;
            if (curso == null) return;
            _lblDetalle.Text = "Fecha: " + (curso.Fecha.HasValue ? curso.Fecha.Value.ToString("dd/MM/yyyy") : "Sin fecha") +
                "\r\nActividades registradas: " + curso.Actividades + "\r\n\r\n" +
                (string.IsNullOrWhiteSpace(curso.Descripcion) ? "Sin descripción." : curso.Descripcion);
        }

        void Confirmar(object sender, EventArgs e)
        {
            var curso = _cboCursos.SelectedItem as CursoResumen;
            if (curso == null) { MessageBox.Show("Selecciona un curso.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var resultado = RepositorioCursos.Inscribir(_idEstudiante, curso.Id);
            if (!resultado.Ok) { MessageBox.Show(resultado.Mensaje, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            IdCursoInscrito = curso.Id; DialogResult = DialogResult.OK; Close();
        }
    }

    internal sealed class FrmNuevaActividad : Form
    {
        readonly TextBox _txtNombre;
        readonly TextBox _txtDescripcion;
        readonly DateTimePicker _fecha;
        public string NombreActividad => _txtNombre.Text.Trim();
        public string DescripcionActividad => _txtDescripcion.Text.Trim();
        public DateTime FechaActividad => _fecha.Value.Date;

        public FrmNuevaActividad(string nombreCurso)
        {
            Text = "Agregar actividad"; Size = new Size(560, 480); MinimumSize = new Size(500, 420);
            StartPosition = FormStartPosition.CenterParent; FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false; BackColor = Styles.Fondo; Font = Styles.F("Segoe UI", 10F);
            var contenido = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(22), ColumnCount = 1, RowCount = 8 };
            contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            contenido.Controls.Add(new Label { Text = "Nueva actividad", Font = Styles.F("Segoe UI Semibold", 16F), ForeColor = Styles.Navy, Dock = DockStyle.Fill });
            contenido.Controls.Add(new Label { Text = "Curso: " + nombreCurso, ForeColor = Styles.Gris, Dock = DockStyle.Fill });
            contenido.Controls.Add(new Label { Text = "Nombre de actividad", ForeColor = Styles.Gris, Dock = DockStyle.Fill });
            _txtNombre = new TextBox { Dock = DockStyle.Fill, MaxLength = 150 };
            contenido.Controls.Add(_txtNombre);
            contenido.Controls.Add(new Label { Text = "Descripción", ForeColor = Styles.Gris, Dock = DockStyle.Fill });
            _txtDescripcion = new TextBox { Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Vertical, MaxLength = 2000 };
            contenido.Controls.Add(_txtDescripcion);
            var fechaPanel = new Panel { Dock = DockStyle.Fill };
            fechaPanel.Controls.Add(new Label { Text = "Fecha de realización (la semana se calcula desde esta fecha)", Dock = DockStyle.Left, Width = 360, ForeColor = Styles.Gris });
            _fecha = new DateTimePicker { Dock = DockStyle.Right, Width = 140, Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            fechaPanel.Controls.Add(_fecha);
            contenido.Controls.Add(fechaPanel);
            var acciones = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            var guardar = Styles.Boton("Guardar actividad", Styles.Azul, Color.White); guardar.Width = 165; guardar.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(NombreActividad)) { MessageBox.Show("Escribe el nombre de la actividad.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); _txtNombre.Focus(); return; }
                DialogResult = DialogResult.OK; Close();
            };
            var cancelar = Styles.BotonContorno("Cancelar", Styles.Borde, Styles.Navy); cancelar.Width = 110; cancelar.DialogResult = DialogResult.Cancel;
            acciones.Controls.Add(guardar); acciones.Controls.Add(cancelar); contenido.Controls.Add(acciones);
            Controls.Add(contenido); AcceptButton = guardar; CancelButton = cancelar;
        }
    }
}
