using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LiveChartsCore;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.WinForms;
using SeguimientoEducativo.Datos;
using SkiaSharp;

namespace SeguimientoEducativo.Presentacion
{
                 
                                                             
                                                                           
                                                    
                                                                                   
                                                   
                                                                               
                  
    public class PanelGraficos : UserControl
    {
        const string ColAzul = "#1D4ED8";
        const string ColAzulClaro = "#93C5FD";
        const string ColVerde = "#15803D";
        const string ColRojo = "#D62F2F";
        const string ColAmarillo = "#F5B800";
        const string ColTexto = "#4B5563";

        readonly CartesianChart _chartAsistencia;
        readonly PieChart _chartDonut;
        readonly CartesianChart _chartEvolucion;
        readonly CartesianChart _chartComparacion;
        Label _subAsistencia, _subDonut, _subEvolucion, _subComparacion;

        public PanelGraficos()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.White;

            _chartAsistencia = new CartesianChart
            {
                LegendPosition = LegendPosition.Bottom
            };
            _chartDonut = new PieChart
            {
                LegendPosition = LegendPosition.Bottom
            };
            _chartEvolucion = new CartesianChart
            {
                LegendPosition = LegendPosition.Bottom
            };
            _chartComparacion = new CartesianChart
            {
                LegendPosition = LegendPosition.Bottom
            };

            var tabla = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                BackColor = Color.White,
                Padding = new Padding(6)
            };
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            tabla.Controls.Add(Tarjeta("Asistencia por curso (%)",
                _chartAsistencia, out _subAsistencia), 0, 0);
            tabla.Controls.Add(Tarjeta("Asistencia vs faltas",
                _chartDonut, out _subDonut), 1, 0);
            tabla.Controls.Add(Tarjeta("Evolución de las evaluaciones",
                _chartEvolucion, out _subEvolucion), 0, 1);
            tabla.Controls.Add(Tarjeta("Primera vs última evaluación",
                _chartComparacion, out _subComparacion), 1, 1);

            Controls.Add(tabla);
        }

                                                                         
                                  
                                                                         
        static Panel Tarjeta(string titulo, Control grafico,
                             out Label subtitulo)
        {
            var borde = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Styles.Borde,
                Padding = new Padding(1),
                Margin = new Padding(6)
            };
            var cuerpo = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(10, 6, 10, 10)
            };
            borde.Controls.Add(cuerpo);

            grafico.Dock = DockStyle.Fill;

            subtitulo = new Label
            {
                Dock = DockStyle.Top,
                Height = 38,
                ForeColor = Styles.GrisSuave,
                Font = Styles.F("Segoe UI", 8.5F),
                TextAlign = ContentAlignment.TopLeft
            };
            var lblTitulo = new Label
            {
                Text = titulo,
                Dock = DockStyle.Top,
                Height = 30,
                ForeColor = Styles.Navy,
                Font = Styles.F("Segoe UI Semibold", 11.5F),
                TextAlign = ContentAlignment.MiddleLeft
            };

            cuerpo.Controls.Add(grafico);          
            cuerpo.Controls.Add(subtitulo);       
            cuerpo.Controls.Add(lblTitulo);                         
            return borde;
        }

                                                                         
                         
                                                                         
        public void Actualizar(List<ResumenCursoProgreso> resumen,
                               List<EvaluacionItem> evaluaciones)
        {
            resumen = resumen ?? new List<ResumenCursoProgreso>();
            evaluaciones = evaluaciones ?? new List<EvaluacionItem>();

            ActualizarAsistencia(resumen);
            ActualizarDonut(resumen);
            ActualizarEvolucion(evaluaciones);
            ActualizarComparacion(evaluaciones);
        }

        void ActualizarAsistencia(List<ResumenCursoProgreso> resumen)
        {
            var cursos = resumen.Where(r => r.Total > 0).ToList();
            if (cursos.Count == 0)
            {
                _chartAsistencia.Series = new ISeries[0];
                _subAsistencia.Text = "Sin registros de asistencia.";
                return;
            }

            _subAsistencia.Text = "Azul: asistencia del estudiante (PA). " +
                "Amarillo: asistencia de todo el curso (PAG).";

            _chartAsistencia.Series = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Name = "Estudiante (PA)",
                    Values = cursos.Select(r =>
                        (double)r.PorcentajeAsistencia).ToArray(),
                    Fill = Pintura(ColAzul),
                    DataLabelsPaint = Pintura("#111827"),
                    DataLabelsSize = 11,
                    DataLabelsPosition = DataLabelsPosition.End
                },
                new ColumnSeries<double>
                {
                    Name = "Curso completo (PAG)",
                    Values = cursos.Select(r =>
                        (double)(r.PorcentajeCurso ?? 0m)).ToArray(),
                    Fill = Pintura(ColAmarillo),
                    DataLabelsPaint = Pintura("#111827"),
                    DataLabelsSize = 11,
                    DataLabelsPosition = DataLabelsPosition.End
                }
            };
            _chartAsistencia.XAxes = new Axis[]
            {
                EjeX(cursos.Select(r => Corto(r.Curso)).ToArray())
            };
            _chartAsistencia.YAxes = new Axis[] { EjePorcentaje() };
        }

        void ActualizarDonut(List<ResumenCursoProgreso> resumen)
        {
            int ca = resumen.Sum(r => r.Asistio);
            int cf = resumen.Sum(r => r.Faltas);
            int ta = ca + cf;

            if (ta == 0)
            {
                _chartDonut.Series = new ISeries[0];
                _subDonut.Text = "Sin registros de asistencia.";
                return;
            }

            decimal pa = CalculosProgreso.Porcentaje(ca, ta);
            decimal pf = CalculosProgreso.Porcentaje(cf, ta);
            _subDonut.Text = "PA = " + pa.ToString("0.##") + " %   ·   PF = " +
                pf.ToString("0.##") + " %   (TA = CA + CF = " + ta + ")";

            _chartDonut.Series = new ISeries[]
            {
                new PieSeries<double>
                {
                    Name = "Asistió (CA = " + ca + ")",
                    Values = new double[] { ca },
                    Fill = Pintura(ColVerde),
                    InnerRadius = 60
                },
                new PieSeries<double>
                {
                    Name = "Faltó (CF = " + cf + ")",
                    Values = new double[] { cf },
                    Fill = Pintura(ColRojo),
                    InnerRadius = 60
                }
            };
        }

        void ActualizarEvolucion(List<EvaluacionItem> evaluaciones)
        {
            var orden = evaluaciones
                .OrderBy(e => e.Fecha).ThenBy(e => e.Id).ToList();
            if (orden.Count == 0)
            {
                _chartEvolucion.Series = new ISeries[0];
                _subEvolucion.Text = "Sin evaluaciones registradas.";
                return;
            }

            var notas = new List<double>();
            var acumulado = new List<double>();
            decimal sumaP = 0, sumaM = 0;
            foreach (var e in orden)
            {
                notas.Add((double)e.Porcentaje);
                sumaP += e.Puntaje;
                sumaM += e.Maximo;
                acumulado.Add((double)CalculosProgreso.Porcentaje(sumaP, sumaM));
            }

            decimal primera = orden.First().Porcentaje;
            decimal ultima = orden.Last().Porcentaje;
            decimal cambio = ultima - primera;
            _subEvolucion.Text = orden.Count < 2
                ? "Hay 1 evaluación. Con más evaluaciones se ve la evolución."
                : "Primera: " + primera.ToString("0.##") + " %  →  Última: " +
                  ultima.ToString("0.##") + " %  (" + Signo(cambio) +
                  " puntos). Promedio actual: " +
                  acumulado.Last().ToString("0.##") + " %.";

            _chartEvolucion.Series = new ISeries[]
            {
                new LineSeries<double>
                {
                    Name = "Nota de cada evaluación (%)",
                    Values = notas.ToArray(),
                    Stroke = Pintura(ColAzul, 3),
                    Fill = PinturaSuave(ColAzul, 55),
                    GeometrySize = 9,
                    GeometryStroke = Pintura(ColAzul, 3),
                    GeometryFill = Pintura("#FFFFFF"),
                    LineSmoothness = 0.3
                },
                new LineSeries<double>
                {
                    Name = "Promedio acumulado (%)",
                    Values = acumulado.ToArray(),
                    Stroke = Pintura(ColAmarillo, 3),
                    Fill = null,
                    GeometrySize = 7,
                    GeometryStroke = Pintura(ColAmarillo, 3),
                    GeometryFill = Pintura("#FFFFFF"),
                    LineSmoothness = 0.3
                }
            };
            _chartEvolucion.XAxes = new Axis[]
            {
                EjeX(orden.Select(e => e.Fecha.ToString("dd/MM")).ToArray())
            };
            _chartEvolucion.YAxes = new Axis[] { EjePorcentaje() };
        }

        void ActualizarComparacion(List<EvaluacionItem> evaluaciones)
        {
            var grupos = evaluaciones
                .GroupBy(e => e.IdCurso)
                .Select(g =>
                {
                    var ordenadas = g.OrderBy(e => e.Fecha)
                        .ThenBy(e => e.Id).ToList();
                    return new
                    {
                        Curso = ordenadas.First().Curso,
                        Primera = ordenadas.First().Porcentaje,
                        Ultima = ordenadas.Last().Porcentaje,
                        Cantidad = ordenadas.Count
                    };
                })
                .OrderBy(x => x.Curso)
                .ToList();

            if (grupos.Count == 0)
            {
                _chartComparacion.Series = new ISeries[0];
                _subComparacion.Text = "Sin evaluaciones registradas.";
                return;
            }

            var conVarias = grupos.Where(x => x.Cantidad >= 2).ToList();
            if (conVarias.Count == 0)
            {
                _subComparacion.Text = "Cada curso tiene una sola evaluación; " +
                    "se necesitan 2 o más para comparar.";
            }
            else
            {
                decimal cambio = conVarias.Average(x => x.Ultima - x.Primera);
                _subComparacion.Text = "Cambio promedio entre la primera y la " +
                    "última evaluación: " + Signo(cambio) + " puntos.";
            }

            _chartComparacion.Series = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Name = "Primera evaluación",
                    Values = grupos.Select(x => (double)x.Primera).ToArray(),
                    Fill = Pintura(ColAzulClaro),
                    DataLabelsPaint = Pintura("#111827"),
                    DataLabelsSize = 11,
                    DataLabelsPosition = DataLabelsPosition.End
                },
                new ColumnSeries<double>
                {
                    Name = "Última evaluación",
                    Values = grupos.Select(x => (double)x.Ultima).ToArray(),
                    Fill = Pintura(ColAzul),
                    DataLabelsPaint = Pintura("#111827"),
                    DataLabelsSize = 11,
                    DataLabelsPosition = DataLabelsPosition.End
                }
            };
            _chartComparacion.XAxes = new Axis[]
            {
                EjeX(grupos.Select(x => Corto(x.Curso)).ToArray())
            };
            _chartComparacion.YAxes = new Axis[] { EjePorcentaje() };
        }

                                                                         
                      
                                                                         
        static SolidColorPaint Pintura(string hex, float grosor = 0)
        {
            return grosor > 0
                ? new SolidColorPaint(SKColor.Parse(hex), grosor)
                : new SolidColorPaint(SKColor.Parse(hex));
        }

        static SolidColorPaint PinturaSuave(string hex, byte alfa)
        {
            return new SolidColorPaint(SKColor.Parse(hex).WithAlpha(alfa));
        }

        static Axis EjeX(string[] etiquetas)
        {
            return new Axis
            {
                Labels = etiquetas,
                LabelsPaint = Pintura(ColTexto),
                TextSize = 11
            };
        }

        static Axis EjePorcentaje()
        {
            return new Axis
            {
                MinLimit = 0,
                MaxLimit = 100,
                Labeler = v => v.ToString("0") + "%",
                LabelsPaint = Pintura(ColTexto),
                SeparatorsPaint = Pintura("#EEF1F6"),
                TextSize = 11
            };
        }

        static string Corto(string texto)
        {
            texto = texto ?? "";
            return texto.Length > 20 ? texto.Substring(0, 19) + "…" : texto;
        }

        static string Signo(decimal valor)
        {
            return (valor >= 0 ? "+" : "") + valor.ToString("0.#");
        }
    }
}
