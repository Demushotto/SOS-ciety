using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MySqlConnector;

namespace SeguimientoEducativo.Presentacion
{
    /// <summary>
    /// Módulo "Progreso": muestra las evaluaciones registradas del
    /// estudiante, su promedio general y un resumen por curso.
    /// </summary>
    public class FrmProgreso : Form
    {
        readonly string _nombreEstudiante;
        readonly string _codigoEstudiante;

        DataGridView _grid;
        Label _lblPromedio;
        Label _lblEvaluaciones;
        Label _lblCursos;
        Label _lblVacio;
        Label _lblSubtitulo;

        public FrmProgreso(string nombreEstudiante, string codigoEstudiante)
        {
            _nombreEstudiante = nombreEstudiante ?? "";
            _codigoEstudiante = codigoEstudiante ?? "";

            Text = "Progreso - " + _nombreEstudiante;
            Size = new Size(1080, 760);
            MinimumSize = new Size(860, 620);
            StartPosition = FormStartPosition.CenterScreen;
            Font = Styles.F("Segoe UI", 10F);
            BackColor = Styles.Fondo;
            AutoScaleMode = AutoScaleMode.Dpi;

            var header = CrearEncabezado();
            var footer = CrearPie();
            var contenido = CrearContenido();

            Controls.Add(contenido); // Fill
            Controls.Add(footer);    // Bottom
            Controls.Add(header);    // Top

            CargarProgreso();
        }

        // ══════════════════════════════════════════════════════════════
        //  Interfaz
        // ══════════════════════════════════════════════════════════════
        Panel CrearEncabezado()
        {
            var p = new Panel
            {
                Dock = DockStyle.Top,
                Height = 96,
                BackColor = Styles.Navy
            };
            p.Controls.Add(Styles.EtiquetaFuerte("Progreso",
                20F, Color.White, 28, 18));

            _lblSubtitulo = new Label
            {
                Text = "Cargando evaluaciones del estudiante...",
                Font = Styles.F("Segoe UI", 9.5F),
                ForeColor = Styles.TextoSuave,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(30, 56)
            };
            p.Controls.Add(_lblSubtitulo);

            var btnCerrar = new Button
            {
                Text = "\uE8BB",
                Font = Styles.F(Styles.Iconos, 12F),
                FlatStyle = FlatStyle.Flat,
                BackColor = Styles.Navy,
                ForeColor = Color.White,
                Dock = DockStyle.Right,
                Width = 56,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatAppearance.MouseOverBackColor = Styles.NavyClaro;
            btnCerrar.Click += (s, e) => Close();
            p.Controls.Add(btnCerrar);
            return p;
        }

        Panel CrearPie()
        {
            var p = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 64,
                BackColor = Color.White,
                Padding = new Padding(24, 12, 24, 12)
            };

            p.Controls.Add(new Label
            {
                Text = "Evaluaciones registradas en la base de datos sos_star.",
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Styles.Gris,
                Font = Styles.F("Segoe UI", 9F),
                BackColor = Color.Transparent
            });

            var btnCerrar = Styles.Boton("Cerrar", Styles.Navy, Color.White);
            btnCerrar.Dock = DockStyle.Right;
            btnCerrar.Width = 150;
            btnCerrar.Click += (s, e) => Close();
            p.Controls.Add(btnCerrar);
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

            var stack = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Styles.Fondo,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 124F));
            stack.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            stack.Controls.Add(CrearResumen(), 0, 0);
            stack.Controls.Add(CrearTarjetaEvaluaciones(), 0, 1);
            contenedor.Controls.Add(stack);
            return contenedor;
        }

        TableLayoutPanel CrearResumen()
        {
            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = Styles.Fondo,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            _lblPromedio = CrearTarjetaResumen(grid, 0,
                "Promedio general", "\uE9D9", Styles.Azul, "—");
            _lblEvaluaciones = CrearTarjetaResumen(grid, 1,
                "Evaluaciones", "\uE9D5", Styles.Rojo, "0");
            _lblCursos = CrearTarjetaResumen(grid, 2,
                "Cursos evaluados", "\uE82D", Styles.Amarillo, "0");
            return grid;
        }

        Label CrearTarjetaResumen(TableLayoutPanel grid, int columna,
            string titulo, string icono, Color acento, string valorInicial)
        {
            var borde = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Styles.Borde,
                Padding = new Padding(1),
                Margin = new Padding(columna == 0 ? 0 : 8, 0,
                                     columna == 2 ? 0 : 8, 16)
            };
            var cuerpo = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            borde.Controls.Add(cuerpo);

            cuerpo.Controls.Add(new Panel
            {
                Dock = DockStyle.Top,
                Height = 4,
                BackColor = acento
            });
            cuerpo.Controls.Add(Styles.Etiqueta(icono, Styles.Iconos,
                18F, acento, 22, 24));
            cuerpo.Controls.Add(Styles.Etiqueta(titulo, "Segoe UI",
                9.5F, Styles.Gris, 54, 22));

            var valor = new Label
            {
                Text = valorInicial,
                Font = Styles.F("Segoe UI Semibold", 22F),
                ForeColor = Styles.Navy,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(22, 48)
            };
            cuerpo.Controls.Add(valor);

            grid.Controls.Add(borde, columna, 0);
            return valor;
        }

        Panel CrearTarjetaEvaluaciones()
        {
            var borde = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Styles.Borde,
                Padding = new Padding(1),
                Margin = new Padding(0)
            };
            var cuerpo = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            borde.Controls.Add(cuerpo);

            var cabecera = new Panel
            {
                Dock = DockStyle.Top,
                Height = 62,
                BackColor = Color.White
            };
            cabecera.Controls.Add(Styles.Etiqueta("\uE9D5", Styles.Iconos,
                17F, Styles.Azul, 22, 18));
            cabecera.Controls.Add(Styles.EtiquetaFuerte(
                "Evaluaciones registradas", 12.5F, Styles.Navy, 54, 18));

            var area = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            _grid = CrearGrid();
            area.Controls.Add(_grid);

            _lblVacio = new Label
            {
                Text = "Este estudiante aún no tiene evaluaciones registradas.",
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Styles.GrisSuave,
                Font = Styles.F("Segoe UI", 10.5F),
                BackColor = Color.White,
                Visible = false
            };
            area.Controls.Add(_lblVacio);
            _lblVacio.BringToFront();

            cuerpo.Controls.Add(area);     // Fill
            cuerpo.Controls.Add(cabecera); // Top

            return borde;
        }

        DataGridView CrearGrid()
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BorderStyle = BorderStyle.None,
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 42,
                GridColor = Styles.Hex("#EEF1F6"),
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                Font = Styles.F("Segoe UI", 10F)
            };
            g.RowTemplate.Height = 42;
            g.DefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            g.DefaultCellStyle.BackColor = Color.White;
            g.DefaultCellStyle.ForeColor = Styles.Texto;
            g.DefaultCellStyle.SelectionBackColor = Styles.Hex("#DBEAFE");
            g.DefaultCellStyle.SelectionForeColor = Styles.Navy;
            g.AlternatingRowsDefaultCellStyle.BackColor = Styles.Hex("#FAFBFD");
            g.ColumnHeadersDefaultCellStyle.BackColor = Styles.Navy;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font =
                Styles.F("Segoe UI Semibold", 10F);
            g.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(10, 0, 10, 0);
            g.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Fecha",
                HeaderText = "Fecha",
                FillWeight = 11
            });
            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Curso",
                HeaderText = "Curso",
                FillWeight = 34
            });
            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Evaluacion",
                HeaderText = "Evaluación",
                FillWeight = 18
            });
            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Puntaje",
                HeaderText = "Puntaje",
                FillWeight = 11,
                DefaultCellStyle =
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });
            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Porcentaje",
                HeaderText = "%",
                FillWeight = 7,
                DefaultCellStyle =
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });
            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Observacion",
                HeaderText = "Observación",
                FillWeight = 26
            });

            foreach (DataGridViewColumn col in g.Columns)
            {
                col.HeaderCell.Style.BackColor = Styles.Navy;
                col.HeaderCell.Style.ForeColor = Color.White;
                col.HeaderCell.Style.SelectionBackColor = Styles.Navy;
                col.HeaderCell.Style.SelectionForeColor = Color.White;
                col.HeaderCell.Style.Font = Styles.F("Segoe UI Semibold", 10F);
                col.HeaderCell.Style.Padding = new Padding(10, 0, 10, 0);
            }
            return g;
        }

        // ══════════════════════════════════════════════════════════════
        //  Datos
        // ══════════════════════════════════════════════════════════════
        void CargarProgreso()
        {
            int idEstudiante = 0;
            string nombreCompleto = _nombreEstudiante;

            try
            {
                using (var conn = Conexion.Abrir())
                {
                    conn.Open();

                    using (var cmdEst = new MySqlCommand(
                        "SELECT id_estudiante, CONCAT(nombre, ' ', apellido) " +
                        "AS nombre_completo FROM estudiante " +
                        "WHERE codigo_estudiante = @codigo LIMIT 1", conn))
                    {
                        cmdEst.Parameters.AddWithValue("@codigo",
                            _codigoEstudiante);
                        using var dr = cmdEst.ExecuteReader();
                        if (dr.Read())
                        {
                            idEstudiante = Convert.ToInt32(dr["id_estudiante"]);
                            nombreCompleto =
                                dr["nombre_completo"].ToString();
                        }
                    }

                    if (idEstudiante == 0)
                    {
                        _lblSubtitulo.Text =
                            "No se encontró el estudiante en la base de datos.";
                        return;
                    }

                    _lblSubtitulo.Text = nombreCompleto +
                        "  ·  Código " + _codigoEstudiante;

                    var cursos = new HashSet<int>();
                    decimal sumaPuntajes = 0;
                    decimal sumaMaximos = 0;
                    int evaluaciones = 0;

                    using (var cmd = new MySqlCommand(
                        "SELECT e.fecha, c.id_curso, c.nombre AS curso, " +
                        "e.tipo_evaluacion, e.puntaje, e.puntaje_maximo, " +
                        "e.observacion " +
                        "FROM evaluacion e " +
                        "INNER JOIN curso c ON c.id_curso = e.id_curso " +
                        "WHERE e.id_estudiante = @id " +
                        "ORDER BY e.fecha DESC, e.id_evaluacion DESC", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", idEstudiante);
                        using var dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            int idCurso = Convert.ToInt32(dr["id_curso"]);
                            decimal puntaje = Convert.ToDecimal(dr["puntaje"]);
                            decimal maximo = Convert.ToDecimal(
                                dr["puntaje_maximo"]);
                            decimal porcentaje = maximo > 0
                                ? Math.Round(puntaje / maximo * 100, 0)
                                : 0;

                            int fila = _grid.Rows.Add(
                                Convert.ToDateTime(dr["fecha"])
                                    .ToString("dd/MM/yyyy"),
                                dr["curso"].ToString(),
                                dr["tipo_evaluacion"].ToString(),
                                puntaje.ToString("0.##") + " / " +
                                    maximo.ToString("0.##"),
                                porcentaje.ToString("0") + " %",
                                dr.IsDBNull(dr.GetOrdinal("observacion"))
                                    ? "" : dr["observacion"].ToString());

                            Color color = porcentaje >= 70 ? Styles.Verde
                                : porcentaje >= 50 ? Styles.Hex("#B45309")
                                : Styles.Rojo;
                            _grid.Rows[fila].Cells["Porcentaje"].Style.ForeColor =
                                color;
                            _grid.Rows[fila].Cells["Porcentaje"].Style.Font =
                                Styles.F("Segoe UI Semibold", 10F);

                            cursos.Add(idCurso);
                            sumaPuntajes += puntaje;
                            sumaMaximos += maximo;
                            evaluaciones++;
                        }
                    }

                    decimal promedio = sumaMaximos > 0
                        ? Math.Round(sumaPuntajes / sumaMaximos * 100, 1)
                        : 0;

                    _lblPromedio.Text = evaluaciones > 0
                        ? promedio.ToString("0.#") + " %"
                        : "—";
                    _lblEvaluaciones.Text = evaluaciones.ToString();
                    _lblCursos.Text = cursos.Count.ToString();

                    if (evaluaciones == 0)
                    {
                        _grid.Visible = false;
                        _lblVacio.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo cargar el progreso del estudiante:\n" +
                    ex.Message, Text, MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
