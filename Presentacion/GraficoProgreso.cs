using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using OxyPlot.WindowsForms;
using SeguimientoEducativo.Datos;

namespace SeguimientoEducativo.Presentacion
{
                 
                                                                          
                                                                           
                                                                   
                                               
                  
    internal sealed class GraficoProgreso : Panel
    {
        static readonly OxyColor Verde = OxyColor.FromRgb(0x15, 0x80, 0x3D);
        static readonly OxyColor Ambar = OxyColor.FromRgb(0xB4, 0x53, 0x09);
        static readonly OxyColor Rojo = OxyColor.FromRgb(0xD6, 0x2F, 0x2F);
        static readonly OxyColor Tinta = OxyColor.FromRgb(0x14, 0x24, 0x3B);
        static readonly OxyColor Tenue = OxyColor.FromRgb(0x6B, 0x72, 0x80);
        static readonly OxyColor Linea = OxyColor.FromRgb(0xE1, 0xE6, 0xEE);
        static readonly OxyColor Grilla = OxyColor.FromRgb(0xEE, 0xF1, 0xF6);

        readonly PlotView _plot;
        readonly Label _vacio;
        List<ResumenCursoProgreso> _datos = new List<ResumenCursoProgreso>();

        public GraficoProgreso()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
            MinimumSize = new Size(240, 100);

            _plot = new PlotView
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Model = CrearModeloVacio()
            };
            _vacio = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Aún no hay notas para graficar.",
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Styles.GrisSuave,
                BackColor = Color.White,
                Font = Styles.F("Segoe UI", 9.5F),
                Visible = true
            };

            Controls.Add(_plot);
            Controls.Add(_vacio);
            _vacio.BringToFront();
        }

        public void Cargar(IEnumerable<ResumenCursoProgreso> datos)
        {
            _datos = (datos ?? Enumerable.Empty<ResumenCursoProgreso>())
                .Where(d => d != null && d.SumaMaximo > 0 &&
                            d.PromedioEvaluaciones.HasValue)
                .OrderBy(d => d.PromedioEvaluaciones.Value)
                .ToList();

            _plot.Model = CrearModelo();
            _plot.InvalidatePlot(true);
            _vacio.Visible = _datos.Count == 0;
            if (_vacio.Visible) _vacio.BringToFront();
        }

        PlotModel CrearModelo()
        {
            var model = new PlotModel
            {
                Background = OxyColors.White,
                PlotAreaBackground = OxyColors.White,
                PlotAreaBorderColor = OxyColors.Transparent,
                PlotAreaBorderThickness = new OxyThickness(0),
                Padding = new OxyThickness(2, 2, 16, 0),
                TextColor = Tenue,
                DefaultFont = "Segoe UI",
                DefaultFontSize = 10,
                IsLegendVisible = false
            };

            if (_datos.Count == 0) return model;

            var categoria = new CategoryAxis
            {
                Key = "materia",
                Position = AxisPosition.Left,
                GapWidth = 0.42,
                IsPanEnabled = false,
                IsZoomEnabled = false,
                AxislineColor = OxyColors.Transparent,
                TicklineColor = OxyColors.Transparent,
                TextColor = Tinta,
                FontSize = 10.5,
                MajorGridlineStyle = LineStyle.None,
                MinorGridlineStyle = LineStyle.None
            };
            foreach (var dato in _datos)
                categoria.Labels.Add(Recortar(dato.Curso, 26));

            var valor = new LinearAxis
            {
                Key = "valor",
                Position = AxisPosition.Bottom,
                Minimum = 0,
                Maximum = 112,
                MajorStep = 25,
                MinorStep = 5,
                IsPanEnabled = false,
                IsZoomEnabled = false,
                AxislineColor = Linea,
                TicklineColor = Linea,
                TextColor = Tenue,
                FontSize = 9.5,
                MajorGridlineColor = Grilla,
                MajorGridlineStyle = LineStyle.Solid,
                MinorGridlineStyle = LineStyle.None,
                LabelFormatter = v => v.ToString("0") + "%",
                ExtraGridlines = new[] { 70.0 },
                ExtraGridlineColor = Ambar,
                ExtraGridlineStyle = LineStyle.Dash,
                ExtraGridlineThickness = 1
            };

            var barras = new BarSeries
            {
                XAxisKey = valor.Key,
                YAxisKey = categoria.Key,
                StrokeThickness = 0,
                LabelPlacement = LabelPlacement.Outside,
                LabelFormatString = "{0:0.#}%",
                LabelColor = Tinta,
                FontSize = 9.5,
                TrackerFormatString = "{1}\nPromedio: {2:0.#}%"
            };
            foreach (var dato in _datos)
            {
                double porcentaje = (double)dato.PromedioEvaluaciones.Value;
                barras.Items.Add(new BarItem
                {
                    Value = porcentaje,
                    Color = ColorDe(porcentaje)
                });
            }

            model.Axes.Add(categoria);
            model.Axes.Add(valor);
            model.Series.Add(barras);
            return model;
        }

        static PlotModel CrearModeloVacio()
        {
            return new PlotModel
            {
                Background = OxyColors.White,
                PlotAreaBackground = OxyColors.White,
                PlotAreaBorderColor = OxyColors.Transparent,
                PlotAreaBorderThickness = new OxyThickness(0)
            };
        }

        static OxyColor ColorDe(double porcentaje)
        {
            return porcentaje >= 70 ? Verde
                : porcentaje >= 50 ? Ambar
                : Rojo;
        }

        static string Recortar(string texto, int maximo)
        {
            if (string.IsNullOrWhiteSpace(texto)) return "Materia";
            texto = texto.Trim();
            return texto.Length <= maximo
                ? texto
                : texto.Substring(0, maximo - 1).TrimEnd() + "…";
        }
    }
}
