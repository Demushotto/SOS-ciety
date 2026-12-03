using System;
using System.Drawing;
using System.Windows.Forms;
using MySqlConnector;

namespace SeguimientoEducativo.Presentacion
{
    /// <summary>Consulta las asistencias del estudiante por materia.</summary>
    public sealed class FrmAsistenciaEstudiante : Form
    {
        readonly string _nombre;
        readonly string _codigo;
        DataGridView _grid, _gridDetalle;
        Label _subtitulo, _resumen, _vacio, _vacioDetalle;

        public FrmAsistenciaEstudiante(string nombreEstudiante, string codigoEstudiante)
        {
            _nombre = nombreEstudiante ?? "";
            _codigo = codigoEstudiante ?? "";
            Text = "Asistencia - " + _nombre;
            Size = new Size(1080, 740);
            MinimumSize = new Size(860, 600);
            StartPosition = FormStartPosition.CenterScreen;
            Font = Styles.F("Segoe UI", 10F);
            BackColor = Styles.Fondo;
            AutoScaleMode = AutoScaleMode.Dpi;

            Controls.Add(CrearContenido());
            Controls.Add(CrearPie());
            Controls.Add(CrearEncabezado());
            CargarAsistencias();
        }

        Panel CrearEncabezado()
        {
            var p = new Panel { Dock = DockStyle.Top, Height = 96, BackColor = Styles.Navy };
            p.Controls.Add(Styles.EtiquetaFuerte("Asistencia por materia", 20F, Color.White, 28, 18));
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
            p.Controls.Add(new Label { Text = "Consulta de registros guardados por materia.", Dock = DockStyle.Fill,
                AutoSize = false, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Styles.Gris,
                Font = Styles.F("Segoe UI", 9F), BackColor = Color.Transparent });
            var cerrar = Styles.BotonContorno("Cerrar", Styles.Borde, Styles.Navy);
            cerrar.Dock = DockStyle.Right; cerrar.Width = 130; cerrar.Click += (s, e) => Close();
            p.Controls.Add(cerrar);
            return p;
        }

        Panel CrearContenido()
        {
            var outer = new Panel { Dock = DockStyle.Fill, BackColor = Styles.Fondo, Padding = new Padding(28, 22, 28, 22) };
            var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20) };
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Color.White };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 43));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 57));
            _resumen = new Label { Text = "Registros de asistencia", Dock = DockStyle.Fill,
                Font = Styles.F("Segoe UI Semibold", 14F), ForeColor = Styles.Navy, TextAlign = ContentAlignment.MiddleLeft };
            _grid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false, RowHeadersVisible = false, MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                ColumnHeadersHeight = 38,
                EnableHeadersVisualStyles = false, GridColor = Styles.Borde };
            _grid.ColumnHeadersDefaultCellStyle.BackColor = Styles.Navy;
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _grid.ColumnHeadersDefaultCellStyle.Font = Styles.F("Segoe UI Semibold", 9F);
            _grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            _grid.DefaultCellStyle.Padding = new Padding(6);
            _grid.RowTemplate.MinimumHeight = 38;
            _grid.Columns.Add("Materia", "Materia");
            _grid.Columns.Add("Registros", "Clases registradas");
            _grid.Columns.Add("Presentes", "Asistencias");
            _grid.Columns.Add("Ausencias", "Inasistencias");
            _grid.Columns.Add("Porcentaje", "Porcentaje");
            _grid.Columns[0].MinimumWidth = 220;
            _grid.Columns[1].MinimumWidth = 120;
            _grid.Columns[2].MinimumWidth = 100;
            _grid.Columns[3].MinimumWidth = 110;
            _grid.Columns[4].MinimumWidth = 95;
            _grid.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            foreach (DataGridViewColumn c in _grid.Columns)
            { c.HeaderCell.Style.BackColor = Styles.Navy; c.HeaderCell.Style.ForeColor = Color.White; }
            _vacio = new Label { Text = "Sin asistencias aún.", Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter, ForeColor = Styles.Gris,
                Font = Styles.F("Segoe UI Semibold", 14F), Visible = false };
            var totales = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            totales.Controls.Add(_grid); totales.Controls.Add(_vacio);
            var detalle = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var tituloDetalle = new Label { Text = "Historial de clases: asistencias y ausencias", Dock = DockStyle.Top,
                Height = 36, Font = Styles.F("Segoe UI Semibold", 12F), ForeColor = Styles.Navy,
                TextAlign = ContentAlignment.MiddleLeft };
            _gridDetalle = CrearGridDetalle();
            _vacioDetalle = new Label { Text = "Todavía no hay clases registradas.", Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter, ForeColor = Styles.Gris, Visible = false };
            detalle.Controls.Add(_gridDetalle); detalle.Controls.Add(_vacioDetalle); detalle.Controls.Add(tituloDetalle);
            layout.Controls.Add(_resumen, 0, 0); layout.Controls.Add(totales, 0, 1); layout.Controls.Add(detalle, 0, 2);
            card.Controls.Add(layout);
            outer.Controls.Add(card);
            return outer;
        }

        static DataGridView CrearGridDetalle()
        {
            var g = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
                RowHeadersVisible = false, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells, BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None, ColumnHeadersHeight = 38,
                EnableHeadersVisualStyles = false, GridColor = Styles.Borde };
            g.ColumnHeadersDefaultCellStyle.BackColor = Styles.Navy; g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = Styles.F("Segoe UI Semibold", 9F);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            g.Columns.Add("Fecha", "Fecha"); g.Columns.Add("Materia", "Materia");
            g.Columns.Add("Actividad", "Clase / actividad"); g.Columns.Add("Estado", "Estado");
            g.Columns[0].MinimumWidth = 95;
            g.Columns[1].MinimumWidth = 200;
            g.Columns[2].MinimumWidth = 180;
            g.Columns[3].MinimumWidth = 95;
            g.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            foreach (DataGridViewColumn c in g.Columns) { c.HeaderCell.Style.BackColor = Styles.Navy; c.HeaderCell.Style.ForeColor = Color.White; }
            return g;
        }

        void CargarAsistencias()
        {
            try
            {
                using var conn = Conexion.Abrir();
                conn.Open();
                int idEstudiante;
                using (var cmd = new MySqlCommand("SELECT id_estudiante, CONCAT(nombre, ' ', apellido) AS nombre FROM estudiante WHERE codigo_estudiante = @codigo LIMIT 1", conn))
                {
                    cmd.Parameters.AddWithValue("@codigo", _codigo);
                    using var dr = cmd.ExecuteReader();
                    if (!dr.Read())
                    {
                        _subtitulo.Text = "No se encontró el estudiante en la base de datos.";
                        _grid.Visible = false;
                        _vacio.Text = "No se encontró el estudiante.";
                        _vacio.Visible = true;
                        return;
                    }
                    idEstudiante = Convert.ToInt32(dr["id_estudiante"]);
                    _subtitulo.Text = dr["nombre"].ToString() + "  ·  Código " + _codigo;
                }

                const string sql =
                    "SELECT c.nombre AS materia, COUNT(a.id_asistencia) AS total, " +
                    "SUM(CASE WHEN a.estado = 'asistio' THEN 1 ELSE 0 END) AS presentes, " +
                    "SUM(CASE WHEN a.estado = 'no asistio' THEN 1 ELSE 0 END) AS ausencias " +
                    "FROM inscripciones i INNER JOIN curso c ON c.id_curso = i.id_curso " +
                    "LEFT JOIN asistencia a ON a.id_estudiante = i.id_estudiante " +
                    "AND a.id_curso = i.id_curso " +
                    "WHERE i.id_estudiante = @id " +
                    "GROUP BY c.id_curso, c.nombre ORDER BY c.nombre";
                int totalRegistros = 0, totalPresentes = 0, totalAusencias = 0;
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", idEstudiante);
                    using var dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        int total = Convert.ToInt32(dr["total"]);
                        int presentes = Convert.ToInt32(dr["presentes"]);
                        int ausencias = Convert.ToInt32(dr["ausencias"]);
                        string porcentaje = total > 0
                            ? Math.Round(presentes * 100m / total, 1).ToString("0.#") + " %"
                            : "—";
                        _grid.Rows.Add(dr["materia"].ToString(), total, presentes, ausencias, porcentaje);
                        totalRegistros += total;
                        totalPresentes += presentes;
                        totalAusencias += ausencias;
                    }
                }

                if (_grid.Rows.Count == 0)
                {
                    _grid.Visible = false;
                    _vacio.Text = "Este estudiante aún no tiene materias inscritas.";
                    _vacio.Visible = true;
                    _resumen.Text = "Sin materias registradas";
                }
                else if (totalRegistros == 0)
                {
                    _vacio.Text = "Sin asistencias aún. Cuando se registre la asistencia, aparecerá aquí por materia.";
                    _vacio.Visible = true;
                    _resumen.Text = "Asistencias registradas: 0";
                }
                else
                {
                    _vacio.Visible = false;
                    decimal promedio = Math.Round(totalPresentes * 100m / totalRegistros, 1);
                    _resumen.Text = "Asistencia promedio: " + promedio.ToString("0.#") + "%  ·  " + totalPresentes +
                        " presentes de " + totalRegistros + " clases  ·  " + totalAusencias + " ausencias";
                }

                using var detalleCmd = new MySqlCommand(
                    "SELECT a.fecha,c.nombre AS materia,COALESCE(ac.nombre,'Clase registrada') AS actividad,a.estado " +
                    "FROM asistencia a INNER JOIN curso c ON c.id_curso=a.id_curso " +
                    "LEFT JOIN actividad ac ON ac.id_actividad=a.id_actividad " +
                    "WHERE a.id_estudiante=@id ORDER BY a.fecha DESC,a.id_asistencia DESC", conn);
                detalleCmd.Parameters.AddWithValue("@id", idEstudiante);
                using var detalleDr = detalleCmd.ExecuteReader();
                _gridDetalle.Rows.Clear();
                while (detalleDr.Read())
                {
                    string estado = detalleDr["estado"].ToString() == "asistio" ? "Asistió" : "No asistió";
                    _gridDetalle.Rows.Add(Convert.ToDateTime(detalleDr["fecha"]).ToString("dd/MM/yyyy"),
                        detalleDr["materia"].ToString(), detalleDr["actividad"].ToString(), estado);
                }
                _gridDetalle.Visible = _gridDetalle.Rows.Count > 0;
                _vacioDetalle.Visible = _gridDetalle.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo consultar la asistencia del estudiante:\n" + ex.Message,
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
