using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SeguimientoEducativo.Datos;

namespace SeguimientoEducativo.Presentacion
{
<<<<<<< HEAD:Aplicacion/Presentacion/FrmProgreso (1).cs
    /// <summary>
    /// Módulo "Progreso" de un estudiante. Tiene tres secciones:
    ///  - Resumen: asistencia (CA, CF, TA, PA, PF, PAG), promedio de
    ///    evaluaciones y alerta de faltas por curso.
    ///  - Asistencia: cada registro; se puede cambiar el estado o eliminar.
    ///  - Evaluaciones: cada nota; se puede agregar, editar o eliminar.
    /// Los porcentajes se calculan desde la base cada vez, así que al
    /// cambiar una nota o una asistencia se actualizan solos.
    /// </summary>
    public class FrmProgreso : Form
=======
                 
                                                                 
                                                                     
                                                     
                                                                            
                                                                        
                                                                      
                                                              
                  
    public class FrmProgreso : BentoForm
>>>>>>> 88e360e (version final semana 18):Presentacion/FrmProgreso.cs
    {
        readonly string _nombreEstudiante;
        readonly string _codigoEstudiante;
        int _idEstudiante;
        bool _ocupado;

        DataGridView _gridResumen, _gridAsistencia, _gridEvaluaciones;
        Label _lblAsistencia, _lblPromedio, _lblEvaluaciones, _lblCursos;
        Label _lblSubtitulo, _lblAlerta;
        Panel _seccionResumen, _seccionAsistencia, _seccionEvaluaciones,
              _seccionGraficos;
        PanelGraficos _graficos;
        Button _tabResumen, _tabAsistencia, _tabEvaluaciones, _tabGraficos;

        public FrmProgreso(string nombreEstudiante, string codigoEstudiante)
        {
            _nombreEstudiante = nombreEstudiante ?? "";
            _codigoEstudiante = codigoEstudiante ?? "";

            Text = "Progreso - " + _nombreEstudiante;
            Size = new Size(1180, 800);
            MinimumSize = new Size(960, 660);
            StartPosition = FormStartPosition.CenterScreen;
            Font = Styles.F("Segoe UI", 10F);
            BackColor = Styles.Fondo;
            AutoScaleMode = AutoScaleMode.Dpi;

            var header = CrearEncabezado();
            var footer = CrearPie();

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
                BackColor = Color.White
            };
            borde.Controls.Add(cuerpo);

            _seccionResumen = CrearSeccionResumen();
            _seccionAsistencia = CrearSeccionAsistencia();
            _seccionEvaluaciones = CrearSeccionEvaluaciones();
            _seccionGraficos = CrearSeccionGraficos();
            cuerpo.Controls.Add(_seccionResumen);
            cuerpo.Controls.Add(_seccionAsistencia);
            cuerpo.Controls.Add(_seccionEvaluaciones);
            cuerpo.Controls.Add(_seccionGraficos);

            var tabs = CrearTabs();
            var tarjetas = CrearTarjetas();

                                                                    
            contenedor.Controls.Add(borde);           
            contenedor.Controls.Add(tabs);                                
            contenedor.Controls.Add(tarjetas);                

            Controls.Add(contenedor);        
            Controls.Add(footer);              
            Controls.Add(header);           

            MostrarSeccion(_seccionResumen);

                                                                               
                                                            
            Activated += (s, e) =>
            {
                if (!_ocupado) Recargar(true);
            };

            Recargar(false);
        }

                                                                         
                                                          
                                                                         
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
                Text = "Cargando información del estudiante...",
                Font = Styles.F("Segoe UI", 9.5F),
                ForeColor = Styles.TextoSuave,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(30, 56)
            };
            p.Controls.Add(_lblSubtitulo);

            var btnCerrar = new Button
            {
                Text = "",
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
                Text = "Los porcentajes se calculan con los registros de " +
                       "asistencia y evaluación de la base sos_star.",
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Styles.Gris,
                Font = Styles.F("Segoe UI", 9F),
                BackColor = Color.Transparent
            });

            var btnCerrar = Styles.Boton("Cerrar", Styles.Navy, Color.White);
            btnCerrar.Dock = DockStyle.Right;
            btnCerrar.Width = 130;
            btnCerrar.Click += (s, e) => Close();

            var btnActualizar = Styles.BotonContorno("Actualizar",
                Styles.Borde, Styles.Navy);
            btnActualizar.Dock = DockStyle.Right;
            btnActualizar.Width = 130;
            btnActualizar.Click += (s, e) => Recargar(false);

            p.Controls.Add(btnActualizar);
            p.Controls.Add(btnCerrar);
            return p;
        }

        TableLayoutPanel CrearTarjetas()
        {
            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 124,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Styles.Fondo,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            for (int i = 0; i < 4; i++)
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            _lblAsistencia = CrearTarjetaResumen(grid, 0,
                "Asistencia general", "", Styles.Verde, "—");
            _lblPromedio = CrearTarjetaResumen(grid, 1,
                "Promedio general", "", Styles.Azul, "—");
            _lblEvaluaciones = CrearTarjetaResumen(grid, 2,
                "Evaluaciones", "", Styles.Rojo, "0");
            _lblCursos = CrearTarjetaResumen(grid, 3,
                "Cursos evaluados", "", Styles.Amarillo, "0");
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
                                     columna == 3 ? 0 : 8, 16)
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

        FlowLayoutPanel CrearTabs()
        {
            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = Styles.Fondo,
                Padding = new Padding(0, 0, 0, 8),
                WrapContents = false
            };
            _tabResumen = CrearTab("Resumen",
                (s, e) => MostrarSeccion(_seccionResumen));
            _tabAsistencia = CrearTab("Asistencia",
                (s, e) => MostrarSeccion(_seccionAsistencia));
            _tabEvaluaciones = CrearTab("Evaluaciones",
                (s, e) => MostrarSeccion(_seccionEvaluaciones));
            flow.Controls.Add(_tabResumen);
            flow.Controls.Add(_tabAsistencia);
            _tabGraficos = CrearTab("Gráficos",
                (s, e) => MostrarSeccion(_seccionGraficos));
            flow.Controls.Add(_tabEvaluaciones);
            flow.Controls.Add(_tabGraficos);
            return flow;
        }

        static Button CrearTab(string texto, EventHandler alHacerClic)
        {
            var b = Styles.Boton(texto, Color.White, Styles.Navy);
            b.Width = 170;
            b.Height = 40;
            b.Margin = new Padding(0, 0, 10, 0);
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = Styles.Borde;
            b.Click += alHacerClic;
            return b;
        }

        void MostrarSeccion(Panel seccion)
        {
            _seccionResumen.Visible = seccion == _seccionResumen;
            _seccionAsistencia.Visible = seccion == _seccionAsistencia;
            _seccionEvaluaciones.Visible = seccion == _seccionEvaluaciones;
            _seccionGraficos.Visible = seccion == _seccionGraficos;
            PintarTab(_tabResumen, seccion == _seccionResumen);
            PintarTab(_tabAsistencia, seccion == _seccionAsistencia);
            PintarTab(_tabEvaluaciones, seccion == _seccionEvaluaciones);
            PintarTab(_tabGraficos, seccion == _seccionGraficos);
        }

        static void PintarTab(Button b, bool activo)
        {
            b.BackColor = activo ? Styles.Navy : Color.White;
            b.ForeColor = activo ? Color.White : Styles.Navy;
        }

                                                                         
                               
                                                                         
        Panel CrearSeccionResumen()
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

            _gridResumen = CrearGrid(
                ("Curso", "Curso", 25F, false),
                ("CA", "Asistió (CA)", 9F, true),
                ("CF", "Faltas (CF)", 9F, true),
                ("TA", "Total (TA)", 9F, true),
                ("PA", "% Asistencia (PA)", 11F, true),
                ("PF", "% Faltas (PF)", 10F, true),
                ("PAG", "Asistencia del curso (PAG)", 12F, true),
                ("Prom", "Promedio evaluaciones", 12F, true),
                ("Estado", "Estado", 10F, true));

            var formulas = new Label
            {
                Text = "PA = CA / TA x 100     PF = CF / TA x 100     " +
                       "TA = CA + CF     Alerta de revisión si CF ≥ " +
                       CalculosProgreso.FaltasParaAlerta,
                Dock = DockStyle.Bottom,
                Height = 38,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0),
                ForeColor = Styles.GrisSuave,
                Font = Styles.F("Segoe UI", 9F),
                BackColor = Color.White
            };

            _lblAlerta = new Label
            {
                Dock = DockStyle.Top,
                Height = 46,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 16, 0),
                ForeColor = Styles.Rojo,
                BackColor = Styles.Hex("#FEF2F2"),
                Font = Styles.F("Segoe UI Semibold", 10F),
                Visible = false
            };

<<<<<<< HEAD:Aplicacion/Presentacion/FrmProgreso (1).cs
            p.Controls.Add(_gridResumen); // Fill
            p.Controls.Add(formulas);     // Bottom
            p.Controls.Add(_lblAlerta);   // Top
=======
            var graficoCard = new BentoCard
            {
                Dock = DockStyle.Fill,
                FillColor = Color.White,
                BorderColor = Styles.Borde,
                BorderThickness = 1F,
                BorderRadius = 14F,
                Padding = new Padding(14),
                Margin = new Padding(0, 0, 0, 8)
            };
            var cabeceraGrafico = new BufferedPanel
            {
                Dock = DockStyle.Top,
                Height = 30,
                BackColor = Color.White,
                Padding = new Padding(0, 0, 0, 4)
            };
            cabeceraGrafico.Controls.Add(new Label
            {
                Text = "Promedio por materia",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Styles.Navy,
                BackColor = Color.White,
                Font = Styles.F("Segoe UI Semibold", 12F)
            });
            _grafico = new GraficoProgreso
            {
                Dock = DockStyle.Fill
            };
            graficoCard.Controls.Add(_grafico);
            graficoCard.Controls.Add(cabeceraGrafico);

            var tablaCard = new BentoCard
            {
                Dock = DockStyle.Fill,
                FillColor = Color.White,
                BorderColor = Styles.Borde,
                BorderThickness = 1F,
                BorderRadius = 14F,
                Padding = new Padding(10),
                Margin = Padding.Empty
            };
            tablaCard.Controls.Add(_gridResumen);        
            tablaCard.Controls.Add(formulas);              
            tablaCard.Controls.Add(_lblAlerta);         

            var layout = new BufferedTableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.White,
                Padding = Padding.Empty,
                Margin = Padding.Empty
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 43F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 57F));
            layout.Controls.Add(graficoCard, 0, 0);
            layout.Controls.Add(tablaCard, 0, 1);
            p.Controls.Add(layout);
>>>>>>> 88e360e (version final semana 18):Presentacion/FrmProgreso.cs
            return p;
        }

        Panel CrearSeccionAsistencia()
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

            _gridAsistencia = CrearGrid(
                ("Fecha", "Fecha", 14F, false),
                ("Curso", "Curso", 38F, false),
                ("Actividad", "Actividad", 30F, false),
                ("Estado", "Estado", 18F, true));

            var barra = CrearBarra();
            var btnEstado = Styles.Boton("Cambiar estado", Styles.Azul,
                Color.White);
            btnEstado.Width = 170;
            btnEstado.Click += CambiarEstadoAsistencia;
            var btnEliminar = Styles.BotonContorno("Eliminar registro",
                Styles.Rojo, Styles.Rojo);
            btnEliminar.Width = 170;
            btnEliminar.Click += EliminarAsistencia;
            var ayuda = CrearAyuda("Selecciona un registro y pulsa " +
                "\"Cambiar estado\" (asistió o faltó). Los porcentajes " +
                "se recalculan al instante.");
            barra.Controls.Add(btnEstado);
            barra.Controls.Add(btnEliminar);
            barra.Controls.Add(ayuda);

            p.Controls.Add(_gridAsistencia);        
            p.Controls.Add(barra);                 
            p.Visible = false;
            return p;
        }

        Panel CrearSeccionEvaluaciones()
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

            _gridEvaluaciones = CrearGrid(
                ("Fecha", "Fecha", 11F, false),
                ("Curso", "Curso", 28F, false),
                ("Evaluacion", "Evaluación", 17F, false),
                ("Puntaje", "Puntaje", 11F, true),
                ("Porcentaje", "%", 8F, true),
                ("Observacion", "Observación", 25F, false));

            var barra = CrearBarra();
            var btnAgregar = Styles.Boton("Agregar evaluación", Styles.Azul,
                Color.White);
            btnAgregar.Width = 190;
            btnAgregar.Click += (s, e) => AbrirEditorEvaluacion(null);
            var btnEditar = Styles.BotonContorno("Editar nota", Styles.Azul,
                Styles.Azul);
            btnEditar.Width = 140;
            btnEditar.Click += EditarEvaluacion;
            var btnEliminar = Styles.BotonContorno("Eliminar", Styles.Rojo,
                Styles.Rojo);
            btnEliminar.Width = 120;
            btnEliminar.Click += EliminarEvaluacion;
            var ayuda = CrearAyuda("Doble clic sobre una fila para editar " +
                "la nota. El promedio se recalcula al guardar.");
            barra.Controls.Add(btnAgregar);
            barra.Controls.Add(btnEditar);
            barra.Controls.Add(btnEliminar);
            barra.Controls.Add(ayuda);

            _gridEvaluaciones.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) EditarEvaluacion(s, EventArgs.Empty);
            };

            p.Controls.Add(_gridEvaluaciones);        
            p.Controls.Add(barra);                   
            p.Visible = false;
            return p;
        }

        Panel CrearSeccionGraficos()
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            _graficos = new PanelGraficos();
            p.Controls.Add(_graficos);
            p.Visible = false;
            return p;
        }

        static FlowLayoutPanel CrearBarra()
        {
            return new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.White,
                Padding = new Padding(12, 10, 12, 6),
                WrapContents = false
            };
        }

        static Label CrearAyuda(string texto)
        {
            return new Label
            {
                Text = texto,
                AutoSize = false,
                Width = 420,
                Height = 40,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Styles.GrisSuave,
                Font = Styles.F("Segoe UI", 9F),
                Margin = new Padding(14, 0, 0, 0)
            };
        }

        DataGridView CrearGrid(
            params (string nombre, string titulo, float peso, bool centro)[] columnas)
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
                ColumnHeadersHeight = 52,
                GridColor = Styles.Hex("#EEF1F6"),
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                Font = Styles.F("Segoe UI", 10F)
            };
            g.RowTemplate.Height = 40;
            g.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            g.DefaultCellStyle.BackColor = Color.White;
            g.DefaultCellStyle.ForeColor = Styles.Texto;
            g.DefaultCellStyle.SelectionBackColor = Styles.Hex("#DBEAFE");
            g.DefaultCellStyle.SelectionForeColor = Styles.Navy;
            g.AlternatingRowsDefaultCellStyle.BackColor = Styles.Hex("#FAFBFD");
            g.ColumnHeadersDefaultCellStyle.BackColor = Styles.Navy;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Styles.Navy;
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font =
                Styles.F("Segoe UI Semibold", 9.5F);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            g.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            g.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            foreach (var c in columnas)
            {
                var col = new DataGridViewTextBoxColumn
                {
                    Name = c.nombre,
                    HeaderText = c.titulo,
                    FillWeight = c.peso
                };
                if (c.centro)
                {
                    col.DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                    col.HeaderCell.Style.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }
                g.Columns.Add(col);
            }
            return g;
        }

                                                                         
                                    
                                                                         
        void Recargar(bool silencioso)
        {
            if (_ocupado) return;
            _ocupado = true;
            try
            {
                _idEstudiante = RepositorioCursos.ObtenerIdEstudiante(
                    _codigoEstudiante);
                if (_idEstudiante <= 0)
                {
                    _lblSubtitulo.Text =
                        "No se encontró el estudiante en la base de datos.";
                    return;
                }
                _lblSubtitulo.Text = _nombreEstudiante +
                    "  ·  Código " + _codigoEstudiante;

                var resumen = RepositorioProgreso.ListarResumenCursos(
                    _idEstudiante);
                var asistencias = RepositorioProgreso.ListarAsistencia(
                    _idEstudiante);
                var evaluaciones = RepositorioProgreso.ListarEvaluaciones(
                    _idEstudiante);

                int idAsistSel = IdSeleccionado(_gridAsistencia);
                int idEvalSel = IdSeleccionado(_gridEvaluaciones);

                LlenarResumen(resumen);
                LlenarAsistencia(asistencias);
                LlenarEvaluaciones(evaluaciones);
                ActualizarTarjetas(resumen, evaluaciones);
                _graficos.Actualizar(resumen, evaluaciones);

                Seleccionar(_gridAsistencia, idAsistSel);
                Seleccionar(_gridEvaluaciones, idEvalSel);
            }
            catch (Exception ex)
            {
                if (!silencioso)
                {
                    MessageBox.Show(
                        "No se pudo cargar el progreso del estudiante:\n" +
                        ex.Message, Text,
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                _ocupado = false;
            }
        }

        void LlenarResumen(List<ResumenCursoProgreso> resumen)
        {
            _gridResumen.Rows.Clear();
            var enAlerta = new List<string>();

            foreach (var r in resumen)
            {
                int fila = _gridResumen.Rows.Add(
                    r.Curso,
                    r.Asistio,
                    r.Faltas,
                    r.Total,
                    r.Total > 0 ? Pct(r.PorcentajeAsistencia) : "—",
                    r.Total > 0 ? Pct(r.PorcentajeFaltas) : "—",
                    r.PorcentajeCurso.HasValue
                        ? Pct(r.PorcentajeCurso.Value) : "—",
                    r.PromedioEvaluaciones.HasValue
                        ? Pct(r.PromedioEvaluaciones.Value) : "—",
                    r.Alerta ? "Alerta" : "Sin alerta");

                var celdas = _gridResumen.Rows[fila].Cells;
                if (r.Total > 0)
                    celdas["PA"].Style.ForeColor = ColorPorcentaje(
                        r.PorcentajeAsistencia);
                if (r.PromedioEvaluaciones.HasValue)
                    celdas["Prom"].Style.ForeColor = ColorPorcentaje(
                        r.PromedioEvaluaciones.Value);
                celdas["Estado"].Style.ForeColor =
                    r.Alerta ? Styles.Rojo : Styles.Verde;
                celdas["Estado"].Style.Font = Styles.F("Segoe UI Semibold", 10F);

                if (r.Alerta) enAlerta.Add(r.Curso);
            }

            if (enAlerta.Count > 0)
            {
                _lblAlerta.Text = "Alerta de revisión: " +
                    CalculosProgreso.FaltasParaAlerta + " o más faltas en " +
                    string.Join(", ", enAlerta) + ".";
                _lblAlerta.Visible = true;
            }
            else
            {
                _lblAlerta.Visible = false;
            }
        }

        void LlenarAsistencia(List<AsistenciaItem> lista)
        {
            _gridAsistencia.Rows.Clear();
            foreach (var a in lista)
            {
                int fila = _gridAsistencia.Rows.Add(
                    a.Fecha.ToString("dd/MM/yyyy"),
                    a.Curso,
                    a.Actividad,
                    a.Presente ? "Asistió" : "Faltó");
                var row = _gridAsistencia.Rows[fila];
                row.Tag = a;
                row.Cells["Estado"].Style.ForeColor =
                    a.Presente ? Styles.Verde : Styles.Rojo;
                row.Cells["Estado"].Style.Font =
                    Styles.F("Segoe UI Semibold", 10F);
            }
        }

        void LlenarEvaluaciones(List<EvaluacionItem> lista)
        {
            _gridEvaluaciones.Rows.Clear();
            foreach (var e in lista)
            {
                int fila = _gridEvaluaciones.Rows.Add(
                    e.Fecha.ToString("dd/MM/yyyy"),
                    e.Curso,
                    e.Tipo,
                    e.Puntaje.ToString("0.##") + " / " +
                        e.Maximo.ToString("0.##"),
                    Pct(e.Porcentaje),
                    e.Observacion);
                var row = _gridEvaluaciones.Rows[fila];
                row.Tag = e;
                row.Cells["Porcentaje"].Style.ForeColor =
                    ColorPorcentaje(e.Porcentaje);
                row.Cells["Porcentaje"].Style.Font =
                    Styles.F("Segoe UI Semibold", 10F);
            }
        }

        void ActualizarTarjetas(List<ResumenCursoProgreso> resumen,
                                List<EvaluacionItem> evaluaciones)
        {
                                                             
            int ca = resumen.Sum(r => r.Asistio);
            int ta = resumen.Sum(r => r.Total);
            _lblAsistencia.Text = ta > 0
                ? Pct(CalculosProgreso.Porcentaje(ca, ta)) : "—";

                                                                          
            decimal sumaPuntaje = evaluaciones.Sum(e => e.Puntaje);
            decimal sumaMaximo = evaluaciones.Sum(e => e.Maximo);
            _lblPromedio.Text = sumaMaximo > 0
                ? Pct(CalculosProgreso.Porcentaje(sumaPuntaje, sumaMaximo))
                : "—";

            _lblEvaluaciones.Text = evaluaciones.Count.ToString();
            _lblCursos.Text = evaluaciones.Select(e => e.IdCurso)
                .Distinct().Count().ToString();
        }

                                                                         
                    
                                                                         
        void CambiarEstadoAsistencia(object sender, EventArgs e)
        {
            var item = AsistenciaSeleccionada();
            if (item == null)
            {
                Aviso("Selecciona primero un registro de asistencia.");
                return;
            }
            Ejecutar(() => RepositorioProgreso.CambiarEstadoAsistencia(
                item.Id, !item.Presente));
        }

        void EliminarAsistencia(object sender, EventArgs e)
        {
            var item = AsistenciaSeleccionada();
            if (item == null)
            {
                Aviso("Selecciona primero un registro de asistencia.");
                return;
            }
            if (!Confirmar("¿Eliminar el registro del " +
                item.Fecha.ToString("dd/MM/yyyy") + " en " + item.Curso + "?"))
                return;
            Ejecutar(() => RepositorioProgreso.EliminarAsistencia(item.Id));
        }

        void EditarEvaluacion(object sender, EventArgs e)
        {
            var item = EvaluacionSeleccionada();
            if (item == null)
            {
                Aviso("Selecciona primero una evaluación.");
                return;
            }
            AbrirEditorEvaluacion(item);
        }

        void EliminarEvaluacion(object sender, EventArgs e)
        {
            var item = EvaluacionSeleccionada();
            if (item == null)
            {
                Aviso("Selecciona primero una evaluación.");
                return;
            }
            if (!Confirmar("¿Eliminar la evaluación \"" + item.Tipo +
                "\" de " + item.Curso + "?"))
                return;
            Ejecutar(() => RepositorioProgreso.EliminarEvaluacion(item.Id));
        }

        void AbrirEditorEvaluacion(EvaluacionItem existente)
        {
            if (_idEstudiante <= 0) return;

            List<CursoResumen> cursos;
            try
            {
                cursos = RepositorioCursos.ListarDelEstudiante(_idEstudiante);
            }
            catch (Exception ex)
            {
                Aviso("No se pudieron leer los cursos:\n" +
                      ex.Message);
                return;
            }

            if (existente == null)
            {
                if (cursos.Count == 0)
                {
                    Aviso("El estudiante no está inscrito en ningún curso.");
                    return;
                }
                if (!Sesion.HayDocente)
                {
                    Aviso("Inicia sesión como educador para registrar " +
                          "evaluaciones.");
                    return;
                }
            }

            _ocupado = true;                                                   
            EvaluacionItem nueva;
            try
            {
                using var dlg = new FrmEditarEvaluacion(cursos, existente);
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                nueva = dlg.Resultado;
            }
            finally
            {
                _ocupado = false;
            }

            if (existente == null) nueva.IdUsuario = Sesion.IdDocente;
            Ejecutar(() => RepositorioProgreso.GuardarEvaluacion(
                _idEstudiante, nueva));
        }

                                                                             
        void Ejecutar(Func<ResultadoOperacion> accion)
        {
            _ocupado = true;
            try
            {
                var r = accion();
                if (!r.Ok)
                {
                    MessageBox.Show(r.Mensaje, Text, MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            finally
            {
                _ocupado = false;
            }
            Recargar(false);
        }

                                                                         
                      
                                                                         
        AsistenciaItem AsistenciaSeleccionada()
        {
            if (_gridAsistencia.CurrentRow == null) return null;
            return _gridAsistencia.CurrentRow.Tag as AsistenciaItem;
        }

        EvaluacionItem EvaluacionSeleccionada()
        {
            if (_gridEvaluaciones.CurrentRow == null) return null;
            return _gridEvaluaciones.CurrentRow.Tag as EvaluacionItem;
        }

        static int IdSeleccionado(DataGridView g)
        {
            if (g.CurrentRow == null) return 0;
            if (g.CurrentRow.Tag is AsistenciaItem a) return a.Id;
            if (g.CurrentRow.Tag is EvaluacionItem e) return e.Id;
            return 0;
        }

        static void Seleccionar(DataGridView g, int id)
        {
            if (id <= 0) return;
            foreach (DataGridViewRow row in g.Rows)
            {
                int rowId = row.Tag is AsistenciaItem a ? a.Id
                    : row.Tag is EvaluacionItem e ? e.Id : 0;
                if (rowId == id)
                {
                    g.ClearSelection();
                    row.Selected = true;
                    g.CurrentCell = row.Cells[0];
                    return;
                }
            }
        }

        static string Pct(decimal valor)
        {
            return valor.ToString("0.##") + " %";
        }

        static Color ColorPorcentaje(decimal pct)
        {
            return pct >= 70 ? Styles.Verde
                : pct >= 50 ? Styles.Hex("#B45309")
                : Styles.Rojo;
        }

        void Aviso(string texto)
        {
            MessageBox.Show(texto, Text, MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        bool Confirmar(string texto)
        {
            return MessageBox.Show(texto, Text, MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}
