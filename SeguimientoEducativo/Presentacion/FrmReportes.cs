using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using MySqlConnector;

namespace SeguimientoEducativo.Presentacion
{
                                                                                          
    public class FrmReportes : Form
    {
        readonly string _nombre;
        readonly string _codigo;
        int _idEstudiante;
        Label _subtitulo, _lblAsistencia, _lblPromedio, _lblObservaciones, _lblVacio;
        DataGridView _gridAsistencia, _gridEvaluaciones;
        readonly List<string> _lineasImpresion = new List<string>();
        PrintDocument _documento;
        int _lineaActual;

        public FrmReportes(string nombreEstudiante, string codigoEstudiante)
        {
            _nombre = nombreEstudiante ?? ""; _codigo = codigoEstudiante ?? "";
            Text = "Reportes - " + _nombre; Size = new Size(1080, 760); MinimumSize = new Size(860, 620);
            StartPosition = FormStartPosition.CenterScreen; Font = Styles.F("Segoe UI", 10F);
            BackColor = Styles.Fondo; AutoScaleMode = AutoScaleMode.Dpi;
            Controls.Add(CrearContenido()); Controls.Add(CrearPie()); Controls.Add(CrearEncabezado());
            CargarReporte();
        }

        Panel CrearEncabezado()
        {
            var p = new Panel { Dock = DockStyle.Top, Height = 96, BackColor = Styles.Navy };
            p.Controls.Add(Styles.EtiquetaFuerte("Reportes", 20F, Color.White, 28, 18));
            _subtitulo = new Label { Text = _nombre + "  ·  Código " + _codigo, Font = Styles.F("Segoe UI", 9.5F),
                ForeColor = Styles.TextoSuave, AutoSize = true, BackColor = Color.Transparent, Location = new Point(30, 56) };
            p.Controls.Add(_subtitulo);
            var cerrar = new Button { Text = "\uE8BB", Font = Styles.F(Styles.Iconos, 12F), FlatStyle = FlatStyle.Flat,
                BackColor = Styles.Navy, ForeColor = Color.White, Dock = DockStyle.Right, Width = 56, Cursor = Cursors.Hand, UseVisualStyleBackColor = false };
            cerrar.FlatAppearance.BorderSize = 0; cerrar.Click += (s, e) => Close(); p.Controls.Add(cerrar);
            return p;
        }

        Panel CrearPie()
        {
            var p = new Panel { Dock = DockStyle.Bottom, Height = 64, BackColor = Color.White, Padding = new Padding(24, 12, 24, 12) };
            p.Controls.Add(new Label { Text = "Resumen actualizado desde los registros de asistencia y evaluación.", Dock = DockStyle.Fill,
                AutoSize = false, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Styles.Gris, Font = Styles.F("Segoe UI", 9F), BackColor = Color.Transparent });
            var cerrar = Styles.BotonContorno("Cerrar", Styles.Borde, Styles.Navy); cerrar.Dock = DockStyle.Right; cerrar.Width = 130; cerrar.Click += (s, e) => Close();
            var imprimir = Styles.Boton("Imprimir reporte", Styles.Azul, Color.White); imprimir.Dock = DockStyle.Right; imprimir.Width = 170; imprimir.Click += Imprimir;
            p.Controls.Add(cerrar); p.Controls.Add(imprimir); return p;
        }

        Panel CrearContenido()
        {
            var outer = new Panel { Dock = DockStyle.Fill, BackColor = Styles.Fondo, Padding = new Padding(24, 16, 24, 16), AutoScroll = true };
            var stack = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 1, RowCount = 4, BackColor = Styles.Fondo, Padding = new Padding(0) };
            stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
            stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 218));
            stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 218));
            stack.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            var resumen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, BackColor = Styles.Fondo, Margin = new Padding(0, 0, 0, 12) };
            for (int i = 0; i < 3; i++) resumen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            _lblAsistencia = ValorResumen("—"); _lblPromedio = ValorResumen("—"); _lblObservaciones = ValorResumen("—");
            resumen.Controls.Add(CrearTarjeta("Asistencia registrada", _lblAsistencia), 0, 0);
            resumen.Controls.Add(CrearTarjeta("Promedio de evaluaciones", _lblPromedio), 1, 0);
            resumen.Controls.Add(CrearTarjeta("Observaciones", _lblObservaciones), 2, 0);

            var panelAsistencia = PanelTabla("Asistencia por curso", out _gridAsistencia);
            _gridAsistencia.Columns.Add("Curso", "Curso"); _gridAsistencia.Columns.Add("Registros", "Registros");
            _gridAsistencia.Columns.Add("Presentes", "Presentes"); _gridAsistencia.Columns.Add("Ausencias", "Ausencias"); _gridAsistencia.Columns.Add("Porcentaje", "Asistencia");
            _gridAsistencia.Columns[0].MinimumWidth = 230;
            _gridAsistencia.Columns[1].MinimumWidth = 90;
            _gridAsistencia.Columns[2].MinimumWidth = 90;
            _gridAsistencia.Columns[3].MinimumWidth = 100;
            _gridAsistencia.Columns[4].MinimumWidth = 95;
            _gridAsistencia.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            var panelEval = PanelTabla("Evaluaciones recientes", out _gridEvaluaciones);
            _gridEvaluaciones.Columns.Add("Fecha", "Fecha"); _gridEvaluaciones.Columns.Add("Curso", "Curso");
            _gridEvaluaciones.Columns.Add("Tipo", "Evaluación"); _gridEvaluaciones.Columns.Add("Puntaje", "Puntaje");
            _gridEvaluaciones.Columns.Add("Porcentaje", "%");
            _gridEvaluaciones.Columns[0].MinimumWidth = 95;
            _gridEvaluaciones.Columns[1].MinimumWidth = 230;
            _gridEvaluaciones.Columns[2].MinimumWidth = 130;
            _gridEvaluaciones.Columns[3].MinimumWidth = 100;
            _gridEvaluaciones.Columns[4].MinimumWidth = 60;
            _gridEvaluaciones.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _lblVacio = new Label { Text = "No hay registros de asistencia ni evaluaciones para este estudiante.", Dock = DockStyle.Fill,
                AutoSize = false, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Styles.Gris, Visible = false, Height = 50 };
            stack.Controls.Add(resumen, 0, 0); stack.Controls.Add(panelAsistencia, 0, 1); stack.Controls.Add(panelEval, 0, 2); stack.Controls.Add(_lblVacio, 0, 3);
            outer.Controls.Add(stack); return outer;
        }

        static Label ValorResumen(string texto) => new Label { Text = texto, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter,
            Font = Styles.F("Segoe UI Semibold", 21F), ForeColor = Styles.Navy, BackColor = Color.White };

        static Control CrearTarjeta(string titulo, Label valor)
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0, 0, 10, 0), Padding = new Padding(8) };
            p.Controls.Add(valor); p.Controls.Add(new Label { Text = titulo, Dock = DockStyle.Top, Height = 26, TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Styles.Gris, Font = Styles.F("Segoe UI", 9F), BackColor = Color.Transparent }); return p;
        }

        static Panel PanelTabla(string titulo, out DataGridView grid)
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14), Margin = new Padding(0, 0, 0, 12) };
            var tituloTabla = new Label { Text = titulo, Dock = DockStyle.Top, Height = 34, Font = Styles.F("Segoe UI Semibold", 12F), ForeColor = Styles.Navy, TextAlign = ContentAlignment.MiddleLeft };
            grid = new DataGridView { ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
                RowHeadersVisible = false, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells, BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                ColumnHeadersHeight = 38,
                EnableHeadersVisualStyles = false, GridColor = Styles.Borde, Dock = DockStyle.Fill };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Styles.Navy; grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = Styles.F("Segoe UI Semibold", 9F);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            grid.DefaultCellStyle.Padding = new Padding(5);
            p.Controls.Add(grid);
            p.Controls.Add(tituloTabla);
            return p;
        }

        void CargarReporte()
        {
            try
            {
                using var conn = Conexion.Abrir(); conn.Open();
                using (var cmd = new MySqlCommand("SELECT id_estudiante, CONCAT(nombre, ' ', apellido) AS nombre FROM estudiante WHERE codigo_estudiante = @codigo LIMIT 1", conn))
                {
                    cmd.Parameters.AddWithValue("@codigo", _codigo); using var dr = cmd.ExecuteReader();
                    if (!dr.Read()) { _subtitulo.Text = "No se encontró el estudiante en la base de datos."; return; }
                    _idEstudiante = Convert.ToInt32(dr["id_estudiante"]); _subtitulo.Text = dr["nombre"].ToString() + "  ·  Código " + _codigo;
                }

                using (var cmd = new MySqlCommand("SELECT c.nombre AS curso, COUNT(*) AS total, SUM(CASE WHEN a.estado = 'asistio' THEN 1 ELSE 0 END) AS presentes, SUM(CASE WHEN a.estado = 'no asistio' THEN 1 ELSE 0 END) AS ausencias, ROUND(100.0 * SUM(CASE WHEN a.estado = 'asistio' THEN 1 ELSE 0 END) / COUNT(*), 1) AS porcentaje FROM asistencia a INNER JOIN curso c ON c.id_curso = a.id_curso WHERE a.id_estudiante = @id GROUP BY c.id_curso, c.nombre ORDER BY c.nombre", conn))
                {
                    cmd.Parameters.AddWithValue("@id", _idEstudiante); using var dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        string pct = Convert.ToDecimal(dr["porcentaje"]).ToString("0.#") + " %";
                        _gridAsistencia.Rows.Add(dr["curso"].ToString(), dr["total"].ToString(), dr["presentes"].ToString(), dr["ausencias"].ToString(), pct);
                        _lineasImpresion.Add("Asistencia | " + dr["curso"] + " | " + dr["presentes"] + " presentes | " + dr["ausencias"] + " ausencias | " + pct);
                    }
                }

                decimal suma = 0, maxima = 0; int totalEval = 0;
                using (var cmd = new MySqlCommand("SELECT e.fecha, c.nombre AS curso, e.tipo_evaluacion, e.puntaje, e.puntaje_maximo FROM evaluacion e INNER JOIN curso c ON c.id_curso = e.id_curso WHERE e.id_estudiante = @id ORDER BY e.fecha DESC, e.id_evaluacion DESC", conn))
                {
                    cmd.Parameters.AddWithValue("@id", _idEstudiante); using var dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        decimal puntaje = Convert.ToDecimal(dr["puntaje"]), maximo = Convert.ToDecimal(dr["puntaje_maximo"]);
                        decimal pct = maximo > 0 ? Math.Round(puntaje * 100m / maximo, 1) : 0;
                        string fecha = Convert.ToDateTime(dr["fecha"]).ToString("dd/MM/yyyy");
                        _gridEvaluaciones.Rows.Add(fecha, dr["curso"].ToString(), dr["tipo_evaluacion"].ToString(), puntaje.ToString("0.##") + " / " + maximo.ToString("0.##"), pct.ToString("0.#") + " %");
                        _lineasImpresion.Add("Evaluación | " + fecha + " | " + dr["curso"] + " | " + dr["tipo_evaluacion"] + " | " + puntaje.ToString("0.##") + "/" + maximo.ToString("0.##") + " (" + pct.ToString("0.#") + " %)");
                        suma += puntaje; maxima += maximo; totalEval++;
                    }
                }
                _lblPromedio.Text = maxima > 0 ? Math.Round(suma * 100m / maxima, 1).ToString("0.#") + " %" : "—";
                using (var cmd = new MySqlCommand("SELECT COUNT(*) FROM observacion WHERE id_estudiante = @id", conn))
                { cmd.Parameters.AddWithValue("@id", _idEstudiante); _lblObservaciones.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString(); }
                int count = 0, present = 0;
                using (var cmd = new MySqlCommand("SELECT COUNT(*) AS total, SUM(CASE WHEN estado = 'asistio' THEN 1 ELSE 0 END) AS presentes FROM asistencia WHERE id_estudiante = @id", conn))
                { cmd.Parameters.AddWithValue("@id", _idEstudiante); using var dr = cmd.ExecuteReader(); if (dr.Read()) { count = Convert.ToInt32(dr["total"]); present = dr.IsDBNull(dr.GetOrdinal("presentes")) ? 0 : Convert.ToInt32(dr["presentes"]); } }
                _lblAsistencia.Text = count > 0 ? Math.Round(present * 100m / count, 1).ToString("0.#") + " %" : "—";
                _lblVacio.Visible = _gridAsistencia.Rows.Count == 0 && totalEval == 0;
                _lineasImpresion.Insert(0, "Asistencia general: " + _lblAsistencia.Text + "    Promedio de evaluación: " + _lblPromedio.Text + "    Observaciones: " + _lblObservaciones.Text);
            }
            catch (Exception ex) { MessageBox.Show("No se pudo generar el reporte:\n" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        void Imprimir(object sender, EventArgs e)
        {
            if (_idEstudiante <= 0) { MessageBox.Show("No hay datos para imprimir.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            _documento = new PrintDocument(); _documento.DocumentName = "Reporte educativo - " + _nombre;
            _documento.PrintPage += DibujarPagina;
            using var vista = new PrintPreviewDialog { Document = _documento, Width = 900, Height = 700 };
            vista.ShowDialog(this);
        }

        void DibujarPagina(object sender, PrintPageEventArgs e)
        {
            using var titulo = new Font("Segoe UI", 16, FontStyle.Bold);
            using var texto = new Font("Segoe UI", 10);
            float y = e.MarginBounds.Top;
            e.Graphics.DrawString("Reporte educativo", titulo, Brushes.Black, e.MarginBounds.Left, y); y += 34;
            e.Graphics.DrawString(_nombre + "  ·  Código " + _codigo, texto, Brushes.Black, e.MarginBounds.Left, y); y += 28;
            e.Graphics.DrawString("Generado: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), texto, Brushes.Black, e.MarginBounds.Left, y); y += 30;
            while (_lineaActual < _lineasImpresion.Count && y < e.MarginBounds.Bottom - 24)
            {
                e.Graphics.DrawString(_lineasImpresion[_lineaActual], texto, Brushes.Black, new RectangleF(e.MarginBounds.Left, y, e.MarginBounds.Width, 42));
                y += 24; _lineaActual++;
            }
            e.HasMorePages = _lineaActual < _lineasImpresion.Count;
            if (!e.HasMorePages) _lineaActual = 0;
        }
    }
}
