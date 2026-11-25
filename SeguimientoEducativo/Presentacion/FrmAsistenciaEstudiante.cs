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
        DataGridView _grid;
        Label _subtitulo, _resumen, _vacio;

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
            _resumen = new Label { Text = "Registros de asistencia", Dock = DockStyle.Top, Height = 48,
                Font = Styles.F("Segoe UI Semibold", 14F), ForeColor = Styles.Navy, TextAlign = ContentAlignment.MiddleLeft };
            _grid = new DataGridView { ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false, RowHeadersVisible = false, MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false, GridColor = Styles.Borde };
            _grid.ColumnHeadersDefaultCellStyle.BackColor = Styles.Navy;
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _grid.ColumnHeadersDefaultCellStyle.Font = Styles.F("Segoe UI Semibold", 9F);
            _grid.DefaultCellStyle.Padding = new Padding(6);
            _grid.RowTemplate.MinimumHeight = 38;
            _grid.Columns.Add("Materia", "Materia");
            _grid.Columns.Add("Registros", "Clases registradas");
            _grid.Columns.Add("Presentes", "Asistencias");
            _grid.Columns.Add("Ausencias", "Inasistencias");
            _grid.Columns.Add("Porcentaje", "Porcentaje");
            _grid.Columns[0].FillWeight = 40;
            foreach (DataGridViewColumn c in _grid.Columns)
            { c.HeaderCell.Style.BackColor = Styles.Navy; c.HeaderCell.Style.ForeColor = Color.White; }
            _vacio = new Label { Text = "Sin asistencias aún.", Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter, ForeColor = Styles.Gris,
                Font = Styles.F("Segoe UI Semibold", 14F), Visible = false };
            card.Controls.Add(_grid);
            card.Controls.Add(_vacio);
            card.Controls.Add(_resumen);
            outer.Controls.Add(card);
            return outer;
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
                    _resumen.Text = "Total: " + totalRegistros + " clases  ·  " + totalPresentes +
                        " asistencias  ·  " + totalAusencias + " inasistencias";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo consultar la asistencia del estudiante:\n" + ex.Message,
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
